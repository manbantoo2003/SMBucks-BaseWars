namespace Sandbox;

/// <summary>
/// Global printer hooks — subscribe once from Shop UI, raid tools, or health bars later.
/// </summary>
public static class PrinterEvents
{
	public static event Action<MoneyPrinter> OnPrinterBought;
	public static event Action<MoneyPrinter> OnPrinterUpgraded;
	public static event Action<MoneyPrinter> OnPrinterDestroyed;

	internal static void RaiseBought( MoneyPrinter printer ) => OnPrinterBought?.Invoke( printer );
	internal static void RaiseUpgraded( MoneyPrinter printer ) => OnPrinterUpgraded?.Invoke( printer );
	internal static void RaiseDestroyed( MoneyPrinter printer ) => OnPrinterDestroyed?.Invoke( printer );
}
