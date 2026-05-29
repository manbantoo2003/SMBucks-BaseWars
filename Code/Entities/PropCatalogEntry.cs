namespace Sandbox;

public sealed class PropCatalogEntry
{
	[Property] public PrefabFile Prefab { get; set; }
	[Property] public string Id { get; set; } = "";
	[Property] public string DisplayName { get; set; } = "Custom Prop";
	[Property] public PropCategory Category { get; set; } = PropCategory.Utility;
	[Property] public int Tier { get; set; } = 1;
	[Property] public int Cost { get; set; } = 25;
	[Property] public int IncomePerTick { get; set; }
	[Property] public bool ShowInSpawnMenu { get; set; } = true;
	[Property] public bool ShowInShop { get; set; }
	[Property] public bool AutoAttachGameplay { get; set; } = true;
}
