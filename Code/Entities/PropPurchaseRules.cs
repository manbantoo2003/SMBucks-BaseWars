namespace Sandbox;

public static class PropPurchaseRules
{
	public static bool IsResearchUnlocked( PlayerStats stats, PropDefinition definition )
	{
		if ( definition.Category == PropCategory.Utility )
			return true;

		if ( string.IsNullOrEmpty( definition.RequiredResearchId ) )
			return true;

		if ( stats is null )
			return false;

		return PlayerResearch.HasCompleted( stats, definition.RequiredResearchId );
	}

	public static bool IsVisibleInShop( PlayerStats stats, PropDefinition definition )
		=> definition.Category == PropCategory.Printer;

	public static bool CanSpawn( PropDefinition definition )
		=> definition.Prefab is not null || PropFactory.CanBuild( definition );

	public static bool HasValidPrefab( PropDefinition definition )
		=> CanSpawn( definition );

	public static bool CanAfford( PlayerStats stats, PropDefinition definition )
	{
		if ( stats is null )
			return false;

		return stats.Money >= definition.Cost;
	}

	public static bool CanPurchase( PlayerStats stats, PropDefinition definition )
	{
		if ( stats is null || !HasValidPrefab( definition ) )
			return false;

		if ( !CanAfford( stats, definition ) )
			return false;

		if ( !IsResearchUnlocked( stats, definition ) )
			return false;

		return true;
	}

	public static string GetLockReason( PlayerStats stats, PropDefinition definition )
	{
		if ( stats is null )
			return "No player";

		if ( stats.Money < definition.Cost )
			return $"Need ${definition.Cost}";

		if ( !CanSpawn( definition ) )
			return "Cannot spawn (no model)";

		if ( !string.IsNullOrEmpty( definition.RequiredResearchId )
			&& !PlayerResearch.HasCompleted( stats, definition.RequiredResearchId ) )
			return "Research required";

		return "";
	}
}
