namespace Sandbox;

/// <summary>
/// Shop printer rows — always three tiers, does not depend on Razor @code or foreach over dynamic lists.
/// </summary>
public static class ShopCatalog
{
	public const int MinTier = 1;
	public const int MaxTier = 3;

	public static string GetPrinterId( int tier ) => $"printer_tier{tier}";

	public static PropDefinition GetDefinition( int tier )
	{
		var id = GetPrinterId( tier );
		if ( PropRegistry.TryGetDefinition( id, out var def ) )
			return def;

		return CreateFallback( tier );
	}

	static PropDefinition CreateFallback( int tier ) => new()
	{
		Id = GetPrinterId( tier ),
		DisplayName = $"Money Printer (T{tier})",
		Category = PropCategory.Printer,
		Tier = tier,
		MaxHealth = BalanceTable.GetPrinterHealth( tier ),
		Cost = BalanceTable.GetPrinterCost( tier ),
		IncomePerTick = BalanceTable.GetPrinterIncome( tier ),
		RaidResistance = 1f,
		RequiredResearchId = tier switch
		{
			2 => "printer_tier2",
			3 => "printer_tier3",
			_ => ""
		},
		ModelPath = "models/dev/box.vmdl",
		ModelTint = BalanceTable.GetTierTint( tier, true ),
		Prefab = null
	};

	public static string GetDisplayName( int tier ) => GetDefinition( tier ).DisplayName;

	public static string GetMetaLine( int tier )
	{
		var def = GetDefinition( tier );
		return $"T{def.Tier} · ${def.IncomePerTick}/10s · ${def.Cost}";
	}
}
