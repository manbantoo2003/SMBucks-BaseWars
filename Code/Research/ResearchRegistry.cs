namespace Sandbox;

public static class ResearchRegistry
{
	static List<ResearchDefinition> _definitions;

	public static IReadOnlyList<ResearchDefinition> All
	{
		get
		{
			EnsureInitialized();
			return _definitions;
		}
	}

	public static bool TryGet( string id, out ResearchDefinition definition )
	{
		EnsureInitialized();
		definition = _definitions.FirstOrDefault( x => x.Id == id );
		return !string.IsNullOrEmpty( definition.Id );
	}

	static void EnsureInitialized()
	{
		if ( _definitions is not null )
			return;

		_definitions = new List<ResearchDefinition>
		{
			Def( "printer_tier2", "Printer Tier 2", 300, 30f, unlocksProp: "printer_tier2" ),
			Def( "printer_tier3", "Printer Tier 3", 800, 60f, "printer_tier2", unlocksProp: "printer_tier3" ),
			Def( "money_bank", "Personal Bank", 500, 45f, "printer_tier2" ),
			Def( "prop_tier2", "Defense Tier 2", 250, 25f, unlocksProp: "prop_tier2" ),
			Def( "prop_tier3", "Defense Tier 3", 700, 55f, "prop_tier2", unlocksProp: "prop_tier3" ),
			Def( "turret_tier1", "Turret Tier 1", 400, 40f, "printer_tier2", unlocksProp: "turret_tier1" ),
			Def( "turret_tier2", "Turret Tier 2", 900, 50f, "turret_tier1", unlocksProp: "turret_tier2" ),
			Def( "turret_tier3", "Turret Tier 3", 1500, 75f, "turret_tier2", unlocksProp: "turret_tier3" ),
			Def( "pistol", "Basic Pistol", 200, 20f, unlocksWeapon: "pistol" ),
			Def( "smg", "SMG", 600, 45f, "pistol", unlocksWeapon: "smg" )
		};
	}

	static ResearchDefinition Def( string id, string name, int cost, float duration, string prereq = null, string unlocksProp = null, string unlocksWeapon = null )
	{
		return new ResearchDefinition
		{
			Id = id,
			DisplayName = name,
			Cost = cost,
			DurationSeconds = duration,
			PrerequisiteIds = string.IsNullOrEmpty( prereq ) ? Array.Empty<string>() : new[] { prereq },
			UnlocksPropIds = string.IsNullOrEmpty( unlocksProp ) ? Array.Empty<string>() : new[] { unlocksProp },
			UnlocksWeaponIds = string.IsNullOrEmpty( unlocksWeapon ) ? Array.Empty<string>() : new[] { unlocksWeapon }
		};
	}
}
