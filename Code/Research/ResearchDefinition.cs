namespace Sandbox;

public struct ResearchDefinition
{
	public string Id;
	public string DisplayName;
	public int Cost;
	public float DurationSeconds;
	public string[] PrerequisiteIds;
	public string[] UnlocksPropIds;
	public string[] UnlocksWeaponIds;
}
