namespace Sandbox;

public static class EconomyConfig
{
	public const float PrinterTickInterval = 10f;
	public const float MoneyPickupLifetime = 90f;
	public const float MoneyPickupCollectRadius = 80f;
	public const float MoneyPickupCollectDelay = 0.5f;
	public const float MoneyStackRadius = 32f;
	public const float MoneyStackScanInterval = 0.25f;
	public const int MaxMoneyPilesPerOwner = 8;

	public static int GetPrinterIncome( int tier ) => BalanceTable.GetPrinterIncome( tier );
}
