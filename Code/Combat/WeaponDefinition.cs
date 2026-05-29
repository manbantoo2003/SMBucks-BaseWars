namespace Sandbox;

public enum WeaponCategory
{
	RaidTool,
	Gun,
	Melee
}

public struct WeaponDefinition
{
	public string Id;
	public string DisplayName;
	public WeaponCategory Category;
	public float RaidDamage;
	public float PlayerDamage;
	public float Range;
	public float FireInterval;
	public int Cost;
	public string RequiredResearchId;
}
