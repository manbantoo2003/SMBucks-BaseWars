using System.Collections.Generic;

namespace Sandbox;

/// <summary>
/// Server-authoritative game rules and economy helpers.
/// </summary>
public sealed class GameManager : Component
{
	public static GameManager Instance { get; private set; }

	[Property] public int StartingMoney { get; set; } = 500;
	[Property] public int MaxPropsPerPlayer { get; set; } = 32;
	[Property] public float RaidRewardPercent { get; set; } = 0.25f;
	[Property] public float DeathMoneyDropPercent { get; set; } = 0.1f;

	readonly Dictionary<Guid, PlayerStats> _playersByConnection = new();

	protected override void OnAwake()
	{
		Instance = this;
	}

	protected override void OnStart()
	{
		if ( !Networking.IsHost )
			return;

		var count = PropRegistry.PrinterCount;
		Log.Info( $"PropRegistry ready: {count} printer(s), {PropRegistry.All.Count} total props." );

		if ( count < ShopCatalog.MaxTier )
			Log.Warning( "PropRegistry: expected at least 3 printers — check prefabs/props/printer_tier*.prefab" );
	}

	protected override void OnDestroy()
	{
		if ( Instance == this )
			Instance = null;
	}

	public void RegisterPlayer( Connection connection, PlayerStats stats )
	{
		if ( connection is null || stats is null )
			return;

		_playersByConnection[connection.Id] = stats;
		stats.Money = StartingMoney;
		stats.Health = stats.MaxHealth;
		stats.IsDead = false;

		PlayerTally.For( stats )?.Reset( connection.DisplayName );
	}

	public void UnregisterPlayer( Connection connection )
	{
		if ( connection is null )
			return;

		_playersByConnection.Remove( connection.Id );
	}

	public PlayerStats GetPlayer( Connection connection )
	{
		if ( connection is null )
			return null;

		return _playersByConnection.GetValueOrDefault( connection.Id );
	}

	public PlayerStats GetPlayer( Guid connectionId )
	{
		return _playersByConnection.GetValueOrDefault( connectionId );
	}

	public bool TrySpend( PlayerStats stats, int amount )
	{
		if ( stats is null || amount < 0 )
			return false;

		if ( stats.Money < amount )
			return false;

		stats.Money -= amount;
		return true;
	}

	public void AddMoney( PlayerStats stats, int amount )
	{
		if ( stats is null || amount <= 0 )
			return;

		stats.Money += amount;
	}

	public int CountOwnedProps( Guid ownerId )
	{
		var count = 0;
		foreach ( var prop in Scene.GetAllComponents<PlaceableProp>() )
		{
			if ( prop.OwnerId == ownerId )
				count++;
		}

		return count;
	}

	public bool CanPlaceMore( Guid ownerId )
	{
		return CountOwnedProps( ownerId ) < MaxPropsPerPlayer;
	}

	public void BuyAndSpawn( string propId, Guid connectionId )
	{
		var connection = Connection.Find( connectionId );
		var stats = GetPlayer( connection );
		if ( stats is null )
			return;

		if ( !PropRegistry.TryGet( propId, out var definition ) )
			return;

		if ( !CanPlaceMore( connectionId ) )
			return;

		if ( !PropPurchaseRules.CanPurchase( stats, definition ) )
			return;

		var playerObject = stats.GameObject;
		if ( !playerObject.IsValid() )
			return;

		if ( definition.Category == PropCategory.Printer )
		{
			if ( !TryGetDroppedSpawnTransform( playerObject, out var dropTransform ) )
				return;

			if ( Vector3.DistanceBetween( dropTransform.Position, playerObject.WorldPosition ) > 400f )
				return;

			if ( !TrySpend( stats, definition.Cost ) )
				return;

			SpawnDroppedProp( definition, dropTransform, connectionId, playerObject.WorldTransform.Rotation.Forward, notifyPrinterBought: true );
		}
		else
		{
			var spawnTransform = playerObject.WorldTransform;
			spawnTransform.Position += spawnTransform.Rotation.Forward * 96f;
			spawnTransform.Position += Vector3.Up * 16f;

			if ( Vector3.DistanceBetween( spawnTransform.Position, playerObject.WorldPosition ) > 400f )
				return;

			if ( !TrySpend( stats, definition.Cost ) )
				return;

			SpawnFromDefinition( definition, spawnTransform, connectionId );
		}

		PlayerTally.RecordSpent( stats, definition.Cost );

		if ( definition.Category == PropCategory.Printer )
			PlayerTally.RecordPrinterBought( stats );

		Log.Info( $"Spawned {propId} T{definition.Tier} for {connection.DisplayName}" );
	}

	bool TryGetDroppedSpawnTransform( GameObject playerObject, out Transform transform )
	{
		transform = playerObject.WorldTransform;
		var eyePosition = transform.Position + Vector3.Up * 64f;
		var forward = transform.Rotation.Forward;

		SceneTraceResult trace = SceneTraceUtil.TraceRay(
			playerObject.Scene,
			eyePosition,
			eyePosition + forward * 160f,
			playerObject );

		if ( trace.Hit )
		{
			transform.Position = trace.HitPosition + Vector3.Up * 12f;
			transform.Rotation = Rotation.FromYaw( transform.Rotation.Yaw() );
			return true;
		}

		transform.Position += forward * 96f;
		transform.Position += Vector3.Up * 8f;
		return true;
	}

	public void SpawnDroppedProp( PropDefinition definition, Transform transform, Guid ownerId, Vector3 impulseForward, bool notifyPrinterBought = false )
	{
		var impulse = impulseForward * 140f + Vector3.Up * 100f;
		if ( TrySpawnFromPrefab( definition, transform, ownerId, impulse, notifyPrinterBought ) )
			return;

		PropFactory.Spawn( Scene, definition, transform, ownerId, impulse, notifyPrinterBought );
	}

	public void SpawnMoneyPickup( int amount, Guid sourceOwnerId, Transform transform, GameObject placementIgnore = null )
	{
		if ( amount <= 0 )
			return;

		if ( MoneyPickupStack.TryMergeOnSpawn( Scene, transform.Position, amount, sourceOwnerId, out _ ) )
			return;

		if ( MoneyPickupRegistry.CountForOwner( sourceOwnerId ) >= EconomyConfig.MaxMoneyPilesPerOwner )
		{
			var stats = GetPlayer( sourceOwnerId );
			if ( stats is not null )
			{
				AddMoney( stats, amount );
				return;
			}
		}

		var prefab = PropCatalog.Instance?.ResolveMoneyPickupPrefab()
			?? ResourceLibrary.Get<PrefabFile>( "prefabs/economy/money_pickup.prefab" );
		if ( prefab is null )
			return;

		var prefabScene = SceneUtility.GetPrefabScene( prefab );
		if ( prefabScene is null )
			return;

		var entity = prefabScene.Clone( transform );
		var autoAttach = PropCatalog.Instance?.AutoAttachMoneyPickup ?? true;
		MoneyPickupBootstrap.Ensure( entity, autoAttach );
		MoneyPickupPlacement.FinalizeSpawn( entity, placementIgnore );
		entity.NetworkSpawn();

		if ( entity.Components.TryGet<MoneyPickup>( out var pickup ) )
			pickup.Initialize( amount, sourceOwnerId );
	}

	public void SpawnFromDefinition( PropDefinition definition, Transform transform, Guid ownerId )
	{
		if ( TrySpawnFromPrefab( definition, transform, ownerId ) )
			return;

		PropFactory.Spawn( Scene, definition, transform, ownerId );
	}

	bool TrySpawnFromPrefab( PropDefinition definition, Transform transform, Guid ownerId, Vector3? impulse = null, bool notifyPrinterBought = false )
	{
		if ( definition.Prefab is null )
			return false;

		var prefabScene = SceneUtility.GetPrefabScene( definition.Prefab );
		if ( prefabScene is null )
			return false;

		var entity = prefabScene.Clone( transform );

		var autoAttach = PropCatalog.Instance?.GetAutoAttachGameplay( definition.Id ) ?? true;
		var startMotion = PropPhysicsSetup.WantsMotionOnSpawn( definition, impulse.HasValue );
		PropGameplayBootstrap.Ensure( entity, definition, autoAttach, startMotion );

		entity.NetworkSpawn();

		if ( entity.Components.TryGet<PlaceableProp>( out var prop ) )
			prop.Initialize( definition, ownerId );

		if ( entity.Components.TryGet<MoneyPrinter>( out var printer ) )
			printer.Initialize( definition, ownerId, notifyPrinterBought );

		if ( entity.Components.TryGet<Turret>( out var turret ) )
			turret.Initialize( definition, ownerId );

		// Re-apply after scale/init so defense props keep rigidbody + dynamic collider.
		PropPhysicsSetup.Ensure( entity, definition, startMotion );

		if ( impulse.HasValue && entity.Components.TryGet<Rigidbody>( out var body ) )
		{
			body.MotionEnabled = true;
			body.Velocity = impulse.Value;
		}

		return true;
	}

	public void OnPropDestroyed( PlaceableProp prop, Guid attackerId )
	{
		if ( prop is null || attackerId == Guid.Empty )
			return;

		if ( attackerId == prop.OwnerId )
			return;

		if ( !PropRegistry.TryGet( prop.PropId, out var definition ) )
			return;

		var attacker = GetPlayer( attackerId );

		// Counted before the reward check so zero-value props still show up as a raid.
		PlayerTally.RecordRaid( attacker );

		var reward = (int)(definition.Cost * RaidRewardPercent);
		if ( ZoneManager.Instance is not null )
			reward = ZoneManager.Instance.ApplyRaidBonus( reward );

		if ( reward <= 0 || attacker is null )
			return;

		AddMoney( attacker, reward );
		PlayerTally.RecordEarned( attacker, reward );
		GameMenu.NotifyToast( $"+${reward} raid reward" );
	}

	public void OnPlayerKilled( PlayerStats victim, Guid killerId )
	{
		if ( victim is null )
			return;

		PlayerTally.RecordDeath( victim );

		var killer = killerId != Guid.Empty && killerId != victim.Network.OwnerId
			? GetPlayer( killerId )
			: null;

		PlayerTally.RecordKill( killer );

		var drop = (int)(victim.Money * DeathMoneyDropPercent);
		if ( drop <= 0 )
			return;

		victim.Money = Math.Max( 0, victim.Money - drop );

		if ( killer is null )
			return;

		AddMoney( killer, drop );
		PlayerTally.RecordEarned( killer, drop );
	}

	[Rpc.Host]
	public void CleanupDisconnectedPlayer( Guid ownerId )
	{
		foreach ( var prop in Scene.GetAllComponents<PlaceableProp>().ToArray() )
		{
			if ( prop.OwnerId == ownerId )
				prop.GameObject.Destroy();
		}
	}
}
