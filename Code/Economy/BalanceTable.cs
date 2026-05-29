namespace Sandbox;

public static class BalanceTable
{
	public static int GetPropHealth( int tier ) => tier switch
	{
		1 => 250,
		2 => 500,
		3 => 1000,
		_ => 250
	};

	public static int GetPrinterHealth( int tier ) => tier switch
	{
		1 => 150,
		2 => 300,
		3 => 600,
		_ => 150
	};

	public static int GetPropCost( int tier ) => tier switch
	{
		1 => 100,
		2 => 350,
		3 => 900,
		_ => 100
	};

	public static int GetPrinterCost( int tier ) => tier switch
	{
		1 => 200,
		2 => 600,
		3 => 1500,
		_ => 200
	};

	public static int GetPrinterIncome( int tier ) => tier switch
	{
		1 => 5,
		2 => 12,
		3 => 25,
		_ => 5
	};

	public static Color GetTierTint( int tier, bool isPrinter ) => tier switch
	{
		1 => isPrinter ? new Color( 0.3f, 0.75f, 0.35f ) : new Color( 0.4f, 0.55f, 0.85f ),
		2 => isPrinter ? new Color( 0.2f, 0.85f, 0.5f ) : new Color( 0.35f, 0.65f, 0.95f ),
		3 => isPrinter ? new Color( 0.85f, 0.75f, 0.2f ) : new Color( 0.95f, 0.7f, 0.25f ),
		_ => Color.White
	};

	public static float GetScale( int tier ) => tier switch
	{
		1 => 1f,
		2 => 1.15f,
		3 => 1.3f,
		_ => 1f
	};
}
