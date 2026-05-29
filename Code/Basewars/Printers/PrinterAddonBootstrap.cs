namespace Sandbox;

/// <summary>
/// Basewars.Printers addon — registers tier 1–3 printers and wires default toasts.
/// Add this component to your "Game Systems" object in basewars.scene.
/// </summary>
[Title( "Basewars.Printers Bootstrap" )]
[Category( "Basewars" )]
[Icon( "print" )]
public sealed class PrinterAddonBootstrap : Component
{
	public const int MinTier = 1;
	public const int MaxTier = 3;

	static bool _defaultsHooked;

	protected override void OnAwake()
	{
		EnsureDefaultHooks();
	}

	protected override void OnStart()
	{
		PropRegistry.Invalidate();
		Log.Info( "Basewars.Printers addon loaded — 3 printer tiers registered for Shop UI." );
	}

	/// <summary>
	/// Called by PropRegistry so Shop UI always sees printer_tier1/2/3.
	/// </summary>
	public static void AppendToRegistry( List<PropDefinition> definitions, List<string> customSpawnIds, List<string> customShopIds )
	{
		EnsureDefaultHooks();

		if ( definitions is null )
			return;

		for ( var tier = MinTier; tier <= MaxTier; tier++ )
		{
			var def = CreatePrinterDefinition( tier );
			definitions.RemoveAll( x => x.Id == def.Id );
			definitions.Add( def );

			if ( customSpawnIds is not null && !customSpawnIds.Contains( def.Id ) )
				customSpawnIds.Add( def.Id );

			if ( customShopIds is not null && !customShopIds.Contains( def.Id ) )
				customShopIds.Add( def.Id );
		}
	}

	static PropDefinition CreatePrinterDefinition( int tier )
	{
		var researchId = tier switch
		{
			2 => "printer_tier2",
			3 => "printer_tier3",
			_ => ""
		};

		return new PropDefinition
		{
			Id = $"printer_tier{tier}",
			DisplayName = $"Money Printer (T{tier})",
			Category = PropCategory.Printer,
			Tier = tier,
			MaxHealth = BalanceTable.GetPrinterHealth( tier ),
			Cost = BalanceTable.GetPrinterCost( tier ),
			IncomePerTick = BalanceTable.GetPrinterIncome( tier ),
			RaidResistance = 1f,
			RequiredResearchId = researchId,
			ModelPath = "models/dev/box.vmdl",
			ModelTint = BalanceTable.GetTierTint( tier, true ),
			Prefab = LoadPrefabFile( $"prefabs/props/printer_tier{tier}.prefab" )
		};
	}

	static PrefabFile LoadPrefabFile( string path )
	{
		var prefab = ResourceLibrary.Get<PrefabFile>( path );
		if ( prefab is null )
			Log.Info( $"Basewars.Printers: prefab not loaded ({path}) — dev model fallback will be used." );

		return prefab;
	}

	static void EnsureDefaultHooks()
	{
		if ( _defaultsHooked )
			return;

		_defaultsHooked = true;

		PrinterEvents.OnPrinterBought += printer =>
		{
			GameMenu.NotifyToast( $"Printer bought — Tier {printer.Tier} · ${printer.IncomePerTick}/10s" );
		};

		PrinterEvents.OnPrinterUpgraded += printer =>
		{
			GameMenu.NotifyToast( $"Printer upgraded — Tier {printer.Tier}" );
		};

		PrinterEvents.OnPrinterDestroyed += printer =>
		{
			Log.Info( $"Basewars.Printers: {printer.PropId} destroyed (raid hook ready)." );
		};
	}
}
