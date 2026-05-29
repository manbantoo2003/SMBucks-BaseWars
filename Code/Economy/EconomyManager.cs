namespace Sandbox;

/// <summary>
/// Shared economy helpers — printers call here instead of spawning cash directly.
/// </summary>
public static class EconomyManager
{
	/// <summary>
	/// Drops physical money near a printer (or merges into wallet if too many piles exist).
	/// </summary>
	public static void GiveIncome( MoneyPrinter printer, int amount )
	{
		if ( printer is null || amount <= 0 )
			return;

		if ( GameManager.Instance is null )
			return;

		var ejectTransform = MoneyPickupPlacement.ComputePrinterEject( printer );
		GameManager.Instance.SpawnMoneyPickup( amount, printer.OwnerId, ejectTransform, printer.GameObject );
	}
}
