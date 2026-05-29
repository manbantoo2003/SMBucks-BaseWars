namespace Sandbox;

public static class PropRegistry
{
	static List<PropDefinition> _definitions;
	static List<string> _customSpawnIds = new();
	static List<string> _customShopIds = new();

	public static IReadOnlyList<PropDefinition> All
	{
		get
		{
			EnsureInitialized();
			return _definitions;
		}
	}

	public static IEnumerable<PropDefinition> ByCategory( PropCategory category )
	{
		EnsureInitialized();
		return _definitions.Where( x => x.Category == category );
	}

	public static int PrinterCount => ByCategory( PropCategory.Printer ).Count();

	public static int CustomSpawnCount
	{
		get
		{
			EnsureInitialized();
			return _customSpawnIds.Count;
		}
	}

	public static int CustomShopCount
	{
		get
		{
			EnsureInitialized();
			return _customShopIds.Count;
		}
	}

	public static string GetCustomSpawnId( int index )
	{
		EnsureInitialized();
		if ( index < 0 || index >= _customSpawnIds.Count )
			return "";

		return _customSpawnIds[index];
	}

	public static string GetCustomShopId( int index )
	{
		EnsureInitialized();
		if ( index < 0 || index >= _customShopIds.Count )
			return "";

		return _customShopIds[index];
	}

	public static string GetCustomSpawnLabel( int index )
	{
		var id = GetCustomSpawnId( index );
		if ( !TryGetDefinition( id, out var def ) )
			return "Custom";

		return $"{def.DisplayName} · ${def.Cost}";
	}

	public static string GetCustomShopLabel( int index )
	{
		var id = GetCustomShopId( index );
		if ( !TryGetDefinition( id, out var def ) )
			return "Custom";

		return $"{def.DisplayName} · ${def.Cost}";
	}

	public static bool TryGetDefinition( string id, out PropDefinition definition )
	{
		EnsureInitialized();
		definition = _definitions.FirstOrDefault( x => x.Id == id );
		return !string.IsNullOrEmpty( definition.Id );
	}

	public static bool TryGet( string id, out PropDefinition definition )
	{
		if ( !TryGetDefinition( id, out definition ) )
			return false;

		return PropPurchaseRules.CanSpawn( definition );
	}

	public static void Invalidate()
	{
		_definitions = null;
		_customSpawnIds.Clear();
		_customShopIds.Clear();
	}

	static void EnsureInitialized()
	{
		if ( _definitions is not null )
			return;

		_definitions = new List<PropDefinition>();

		for ( var tier = 1; tier <= 3; tier++ )
			_definitions.Add( CreateDefenseProp( tier ) );

		for ( var tier = 1; tier <= 3; tier++ )
			_definitions.Add( CreateTurret( tier ) );

		_definitions.Add( CreateTestUtility( "test_box", "Test Box", 25, "models/dev/box.vmdl", new Color( 0.7f, 0.7f, 0.75f ) ) );
		_definitions.Add( CreateTestUtility( "test_crate", "Test Crate", 50, "models/dev/box.vmdl", new Color( 0.55f, 0.45f, 0.35f ), tier: 2 ) );
		_definitions.Add( CreateTestUtility( "test_plank", "Test Plank", 35, "models/dev/plane.vmdl", new Color( 0.6f, 0.5f, 0.4f ) ) );

		_customSpawnIds.Clear();
		_customShopIds.Clear();

		PrinterAddonBootstrap.AppendToRegistry( _definitions, _customSpawnIds, _customShopIds );

		var catalog = PropCatalog.Instance ?? Game.ActiveScene?.GetAllComponents<PropCatalog>().FirstOrDefault();
		catalog?.AppendToRegistry( _definitions, _customSpawnIds, _customShopIds );
	}

	static PropDefinition CreateTestUtility( string id, string name, int cost, string model, Color tint, int tier = 1 )
	{
		return new PropDefinition
		{
			Id = id,
			DisplayName = name,
			Category = PropCategory.Utility,
			Tier = tier,
			MaxHealth = BalanceTable.GetPropHealth( tier ),
			Cost = cost,
			IncomePerTick = 0,
			RaidResistance = 1f,
			RequiredResearchId = "",
			ModelPath = model,
			ModelTint = tint,
			Prefab = null
		};
	}

	static PropDefinition CreateDefenseProp( int tier )
	{
		var researchId = tier switch
		{
			2 => "prop_tier2",
			3 => "prop_tier3",
			_ => ""
		};

		return new PropDefinition
		{
			Id = $"prop_tier{tier}",
			DisplayName = $"Defense Prop (T{tier})",
			Category = PropCategory.Defense,
			Tier = tier,
			MaxHealth = BalanceTable.GetPropHealth( tier ),
			Cost = BalanceTable.GetPropCost( tier ),
			IncomePerTick = 0,
			RaidResistance = 1f,
			RequiredResearchId = researchId,
			ModelPath = "models/dev/box.vmdl",
			ModelTint = BalanceTable.GetTierTint( tier, false ),
			Prefab = LoadPrefabFile( $"prefabs/props/prop_tier{tier}.prefab" )
		};
	}

	static PropDefinition CreateTurret( int tier )
	{
		var researchId = tier switch
		{
			1 => "printer_tier2",
			2 => "printer_tier3",
			3 => "turret_tier3",
			_ => ""
		};

		return new PropDefinition
		{
			Id = $"turret_tier{tier}",
			DisplayName = $"Defense Turret (T{tier})",
			Category = PropCategory.Turret,
			Tier = tier,
			MaxHealth = tier switch { 1 => 400, 2 => 800, 3 => 1500, _ => 400 },
			Cost = tier switch { 1 => 500, 2 => 1200, 3 => 2500, _ => 500 },
			IncomePerTick = 0,
			RaidResistance = 1f,
			RequiredResearchId = researchId,
			ModelPath = "models/dev/box.vmdl",
			ModelTint = BalanceTable.GetTierTint( tier, false ),
			Prefab = LoadPrefabFile( $"prefabs/defense/turret_tier{tier}.prefab" )
		};
	}

	static PrefabFile LoadPrefabFile( string path )
	{
		var prefab = ResourceLibrary.Get<PrefabFile>( path );
		if ( prefab is null )
			Log.Info( $"PropRegistry: prefab not loaded ({path}) — will use dev model fallback." );

		return prefab;
	}
}
