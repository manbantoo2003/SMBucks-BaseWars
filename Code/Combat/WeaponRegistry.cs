namespace Sandbox;

public static class WeaponRegistry
{
	static List<WeaponDefinition> _definitions;

	public static IReadOnlyList<WeaponDefinition> All
	{
		get
		{
			EnsureInitialized();
			return _definitions;
		}
	}

	public static bool TryGet( string id, out WeaponDefinition definition )
	{
		EnsureInitialized();
		definition = _definitions.FirstOrDefault( x => x.Id == id );
		return !string.IsNullOrEmpty( definition.Id );
	}

	static void EnsureInitialized()
	{
		if ( _definitions is not null )
			return;

		_definitions = new List<WeaponDefinition>
		{
			new()
			{
				Id = "crowbar",
				DisplayName = "Crowbar",
				Category = WeaponCategory.RaidTool,
				RaidDamage = 25f,
				PlayerDamage = 5f,
				Range = 150f,
				FireInterval = 0.5f,
				Cost = 0
			},
			new()
			{
				Id = "lockpick",
				DisplayName = "Lockpick",
				Category = WeaponCategory.RaidTool,
				RaidDamage = 12f,
				PlayerDamage = 0f,
				Range = 120f,
				FireInterval = 0.25f,
				Cost = 150
			},
			new()
			{
				Id = "pistol",
				DisplayName = "Pistol",
				Category = WeaponCategory.Gun,
				RaidDamage = 0f,
				PlayerDamage = 20f,
				Range = 2000f,
				FireInterval = 0.35f,
				Cost = 250,
				RequiredResearchId = "pistol"
			},
			new()
			{
				Id = "smg",
				DisplayName = "SMG",
				Category = WeaponCategory.Gun,
				RaidDamage = 0f,
				PlayerDamage = 12f,
				Range = 1800f,
				FireInterval = 0.08f,
				Cost = 600,
				RequiredResearchId = "smg"
			}
		};
	}
}
