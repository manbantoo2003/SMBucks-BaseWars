namespace Sandbox;

/// <summary>
/// Drag-and-drop prefab catalog on Game Systems (props, printers, money, tools).
/// </summary>
public sealed class PropCatalog : Component
{
	public static PropCatalog Instance { get; private set; }

	[Property] public List<PropCatalogEntry> Entries { get; set; } = new();
	[Property] public PrefabFile MoneyPickupPrefab { get; set; }
	[Property] public bool AutoAttachMoneyPickup { get; set; } = true;
	[Property] public PrefabFile PhysGunToolPrefab { get; set; }
	[Property] public PrefabFile ToolGunToolPrefab { get; set; }

	readonly Dictionary<string, bool> _autoAttachById = new();

	protected override void OnAwake()
	{
		Instance = this;
	}

	protected override void OnStart()
	{
		if ( Game.IsPlaying )
			PropRegistry.Invalidate();
	}

	protected override void OnDestroy()
	{
		if ( Instance == this )
			Instance = null;
	}

	public bool GetAutoAttachGameplay( string propId )
	{
		if ( string.IsNullOrEmpty( propId ) )
			return true;

		return _autoAttachById.GetValueOrDefault( propId, true );
	}

	public void RebuildAutoAttachMap()
	{
		_autoAttachById.Clear();
		if ( Entries is null )
			return;

		foreach ( var entry in Entries )
		{
			if ( string.IsNullOrEmpty( entry.Id ) )
				continue;

			_autoAttachById[entry.Id] = entry.AutoAttachGameplay;
		}
	}

	public PrefabFile ResolveMoneyPickupPrefab()
	{
		if ( MoneyPickupPrefab is not null )
			return MoneyPickupPrefab;

		return ResourceLibrary.Get<PrefabFile>( "prefabs/economy/money_pickup.prefab" );
	}

	public PrefabFile ResolvePhysGunToolPrefab()
	{
		if ( PhysGunToolPrefab is not null )
			return PhysGunToolPrefab;

		return ResourceLibrary.Get<PrefabFile>( "prefabs/tools/physgun_tool.prefab" );
	}

	public PrefabFile ResolveToolGunToolPrefab()
	{
		if ( ToolGunToolPrefab is not null )
			return ToolGunToolPrefab;

		return ResourceLibrary.Get<PrefabFile>( "prefabs/tools/toolgun_tool.prefab" );
	}

	public void AppendToRegistry( List<PropDefinition> definitions, List<string> customSpawnIds, List<string> customShopIds )
	{
		if ( definitions is null || Entries is null )
			return;

		RebuildAutoAttachMap();

		foreach ( var entry in Entries )
		{
			if ( entry.Prefab is null )
			{
				Log.Warning( $"PropCatalog: skip entry with no prefab ({entry.DisplayName})" );
				continue;
			}

			var id = string.IsNullOrEmpty( entry.Id )
				? entry.DisplayName.Replace( " ", "_" ).ToLowerInvariant()
				: entry.Id;
			var def = new PropDefinition
			{
				Id = id,
				DisplayName = entry.DisplayName,
				Category = entry.Category,
				Tier = entry.Tier,
				MaxHealth = entry.Category == PropCategory.Printer
					? BalanceTable.GetPrinterHealth( entry.Tier )
					: BalanceTable.GetPropHealth( entry.Tier ),
				Cost = entry.Cost,
				IncomePerTick = entry.IncomePerTick,
				RaidResistance = 1f,
				RequiredResearchId = "",
				ModelPath = "models/dev/box.vmdl",
				ModelTint = BalanceTable.GetTierTint( entry.Tier, entry.Category == PropCategory.Printer ),
				Prefab = entry.Prefab
			};

			definitions.RemoveAll( x => x.Id == id );
			definitions.Add( def );

			if ( entry.ShowInSpawnMenu && !customSpawnIds.Contains( id ) )
				customSpawnIds.Add( id );

			if ( entry.ShowInShop && entry.Category == PropCategory.Printer && !customShopIds.Contains( id ) )
				customShopIds.Add( id );
		}
	}
}
