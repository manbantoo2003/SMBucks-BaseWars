namespace Sandbox;

public struct PropDefinition
{
	public string Id;
	public string DisplayName;
	public PropCategory Category;
	public int Tier;
	public int MaxHealth;
	public int Cost;
	public int IncomePerTick;
	public float RaidResistance;
	public string RequiredResearchId;
	public string ModelPath;
	public Color ModelTint;
	public PrefabFile Prefab;

	public bool IsPrinter => Category == PropCategory.Printer;
}
