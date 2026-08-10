namespace Sandbox;

/// <summary>
/// Per-player running tally — kills, deaths and lifetime economy totals for the scoreboard.
/// Counters are written at the same call sites that already move money, so they follow the
/// existing ownership rules (host writes on kills/purchases, the raider's own client on raids).
/// </summary>
public sealed class PlayerTally : Component
{
	[Sync] public string DisplayName { get; set; } = "";
	[Sync] public int Kills { get; set; }
	[Sync] public int Deaths { get; set; }
	[Sync] public int MoneyEarned { get; set; }
	[Sync] public int MoneySpent { get; set; }
	[Sync] public int PrintersBought { get; set; }
	[Sync] public int PropsRaided { get; set; }

	public static PlayerTally Local => For( PlayerStats.Local );

	public static PlayerTally For( PlayerStats stats ) => stats?.Components.Get<PlayerTally>();

	/// <summary>
	/// Falls back to the connection name so a row still reads sensibly before the host
	/// has synced <see cref="DisplayName"/> down.
	/// </summary>
	public string ResolvedName
	{
		get
		{
			if ( !string.IsNullOrEmpty( DisplayName ) )
				return DisplayName;

			return Connection.Find( Network.OwnerId )?.DisplayName ?? "Player";
		}
	}

	/// <summary>Clears the tally for a fresh session and stamps the owning player's name.</summary>
	public void Reset( string displayName )
	{
		DisplayName = displayName ?? "";
		Kills = 0;
		Deaths = 0;
		MoneyEarned = 0;
		MoneySpent = 0;
		PrintersBought = 0;
		PropsRaided = 0;
	}

	public static void RecordKill( PlayerStats killer )
	{
		var tally = For( killer );
		if ( tally is null )
			return;

		tally.Kills++;
	}

	public static void RecordDeath( PlayerStats victim )
	{
		var tally = For( victim );
		if ( tally is null )
			return;

		tally.Deaths++;
	}

	public static void RecordEarned( PlayerStats stats, int amount )
	{
		if ( amount <= 0 )
			return;

		var tally = For( stats );
		if ( tally is null )
			return;

		tally.MoneyEarned += amount;
	}

	public static void RecordSpent( PlayerStats stats, int amount )
	{
		if ( amount <= 0 )
			return;

		var tally = For( stats );
		if ( tally is null )
			return;

		tally.MoneySpent += amount;
	}

	public static void RecordPrinterBought( PlayerStats stats )
	{
		var tally = For( stats );
		if ( tally is null )
			return;

		tally.PrintersBought++;
	}

	public static void RecordRaid( PlayerStats attacker )
	{
		var tally = For( attacker );
		if ( tally is null )
			return;

		tally.PropsRaided++;
	}
}
