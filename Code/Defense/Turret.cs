namespace Sandbox;

/// <summary>
/// Automated defense turret. Requires PlaceableProp on the same GameObject.
/// </summary>
public sealed class Turret : Component
{
	[Sync] public string PropId { get; set; }
	[Sync] public int Tier { get; set; } = 1;
	[Sync] public Guid OwnerId { get; set; }

	[Property] public float Range { get; set; } = 512f;
	[Property] public float Damage { get; set; } = 8f;
	[Property] public float FireInterval { get; set; } = 0.5f;

	TimeSince _timeSinceShot;

	public void Initialize( PropDefinition definition, Guid ownerId )
	{
		PropId = definition.Id;
		Tier = definition.Tier;
		OwnerId = ownerId;

		Range = Tier switch { 1 => 512f, 2 => 768f, 3 => 1024f, _ => 512f };
		Damage = Tier switch { 1 => 8f, 2 => 14f, 3 => 22f, _ => 8f };
		FireInterval = Tier switch { 1 => 0.5f, 2 => 0.35f, 3 => 0.2f, _ => 0.5f };

		if ( Components.TryGet<ModelRenderer>( out var renderer ) )
			renderer.Tint = definition.ModelTint;

		GameObject.WorldScale = Vector3.One * BalanceTable.GetScale( definition.Tier );
	}

	protected override void OnFixedUpdate()
	{
		if ( IsProxy )
			return;

		if ( Components.TryGet<PlaceableProp>( out var prop ) && prop.IsFrozen )
			return;

		if ( Components.TryGet<Rigidbody>( out var body ) && !body.MotionEnabled )
			return;

		if ( _timeSinceShot < FireInterval )
			return;

		var target = FindTarget();
		if ( target is null )
			return;

		_timeSinceShot = 0;
		AimAt( target.GameObject.WorldPosition );
		FireAt( target );
	}

	PlayerStats FindTarget()
	{
		PlayerStats best = null;
		var bestDist = Range;

		foreach ( var stats in Scene.GetAllComponents<PlayerStats>() )
		{
			if ( stats.Network.OwnerId == OwnerId )
				continue;

			if ( stats.IsDead )
				continue;

			var dist = Vector3.DistanceBetween( WorldPosition, stats.GameObject.WorldPosition );
			if ( dist > Range )
				continue;

			if ( dist < bestDist )
			{
				bestDist = dist;
				best = stats;
			}
		}

		return best;
	}

	void AimAt( Vector3 targetPos )
	{
		var dir = (targetPos - WorldPosition).WithZ( 0 );
		if ( dir.Length > 0.01f )
			WorldRotation = Rotation.LookAt( dir.Normal );
	}

	void FireAt( PlayerStats target )
	{
		target.TakeDamage( new CombatDamageInfo
		{
			Amount = Damage,
			Type = DamageType.Bullet,
			AttackerId = OwnerId
		} );
	}
}
