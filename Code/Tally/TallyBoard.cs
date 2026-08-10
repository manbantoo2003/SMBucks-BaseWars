using System.Collections.Generic;

namespace Sandbox;

/// <summary>
/// One scoreboard row — a player's synced tally plus counts read live from the scene.
/// </summary>
public sealed class TallyRow
{
	public string Name { get; set; } = "Player";
	public bool IsLocal { get; set; }
	public bool IsDead { get; set; }
	public int Kills { get; set; }
	public int Deaths { get; set; }
	public int MoneyEarned { get; set; }
	public int MoneySpent { get; set; }
	public int PrintersBought { get; set; }
	public int PropsRaided { get; set; }
	public int Wallet { get; set; }
	public int Bank { get; set; }
	public int PrintersLive { get; set; }

	/// <summary>Deathless players score as their kill count so the column stays sortable.</summary>
	public float Ratio => Deaths <= 0 ? Kills : (float)Kills / Deaths;

	public string RatioDisplay => $"{Ratio:0.00}";
}

/// <summary>
/// Builds the scoreboard snapshot. Read-only — safe to call from UI on any client.
/// </summary>
public static class TallyBoard
{
	/// <summary>Every tracked player, best first.</summary>
	public static List<TallyRow> GetRows()
	{
		var rows = new List<TallyRow>();

		var scene = Game.ActiveScene;
		if ( scene is null )
			return rows;

		var printersByOwner = CountPrintersByOwner( scene );

		foreach ( var tally in scene.GetAllComponents<PlayerTally>() )
		{
			var stats = tally.Components.Get<PlayerStats>();
			var bank = tally.Components.Get<PlayerBankBalance>();

			rows.Add( new TallyRow
			{
				Name = tally.ResolvedName,
				IsLocal = tally.Network.IsOwner,
				IsDead = stats?.IsDead ?? false,
				Kills = tally.Kills,
				Deaths = tally.Deaths,
				MoneyEarned = tally.MoneyEarned,
				MoneySpent = tally.MoneySpent,
				PrintersBought = tally.PrintersBought,
				PropsRaided = tally.PropsRaided,
				Wallet = stats?.Money ?? 0,
				Bank = bank?.BankBalance ?? 0,
				PrintersLive = printersByOwner.GetValueOrDefault( tally.Network.OwnerId )
			} );
		}

		rows.Sort( Compare );
		return rows;
	}

	/// <summary>Kills first, then fewest deaths, then lifetime earnings, then name.</summary>
	static int Compare( TallyRow a, TallyRow b )
	{
		var byKills = b.Kills.CompareTo( a.Kills );
		if ( byKills != 0 )
			return byKills;

		var byDeaths = a.Deaths.CompareTo( b.Deaths );
		if ( byDeaths != 0 )
			return byDeaths;

		var byEarned = b.MoneyEarned.CompareTo( a.MoneyEarned );
		if ( byEarned != 0 )
			return byEarned;

		return string.Compare( a.Name, b.Name, StringComparison.OrdinalIgnoreCase );
	}

	static Dictionary<Guid, int> CountPrintersByOwner( Scene scene )
	{
		var counts = new Dictionary<Guid, int>();

		foreach ( var printer in scene.GetAllComponents<MoneyPrinter>() )
		{
			if ( printer.OwnerId == Guid.Empty )
				continue;

			counts[printer.OwnerId] = counts.GetValueOrDefault( printer.OwnerId ) + 1;
		}

		return counts;
	}
}
