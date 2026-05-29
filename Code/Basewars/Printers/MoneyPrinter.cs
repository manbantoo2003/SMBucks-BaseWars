namespace Sandbox;

/// <summary>
/// Basewars.Printers — prints physical cash every tick interval for the owner to collect.
/// </summary>
[Title( "Money Printer" )]
[Category( "Basewars/Printers" )]
[Icon( "print" )]
public sealed class MoneyPrinter : Component
{
	// -------------------------------------------------------------------------
	// SYNCED DATA — visible in the S&box inspector and synced in multiplayer.
	// [Sync] is s&box network sync (same idea as "Net" in other engines).
	// -------------------------------------------------------------------------

	[Property, Sync] public string PropId { get; set; }
	[Property, Sync] public int Tier { get; set; } = 1;
	[Property, Sync] public Guid OwnerId { get; set; }
	[Property, Sync] public int IncomePerTick { get; set; } = 5;

	// -------------------------------------------------------------------------
	// HOOKS — wire Shop UI, raid tools, and health bars to these later.
	// Instance events on this printer + global events on <see cref="PrinterEvents"/>.
	// -------------------------------------------------------------------------

	public event Action<MoneyPrinter> OnPrinterBought;
	public event Action<MoneyPrinter> OnPrinterUpgraded;
	public event Action<MoneyPrinter> OnPrinterDestroyed;

	// -------------------------------------------------------------------------
	// INTERNAL — timer for the 10-second print loop (server only).
	// -------------------------------------------------------------------------

	TimeSince _timeSinceTick;
	bool _destroyEventRaised;

	// -------------------------------------------------------------------------
	// SETUP — called when the printer is spawned from the shop or prop system.
	// -------------------------------------------------------------------------

	public void Initialize( PropDefinition definition, Guid ownerId, bool notifyBought = false )
	{
		PropId = definition.Id;
		Tier = definition.Tier;
		OwnerId = ownerId;
		IncomePerTick = definition.IncomePerTick > 0
			? definition.IncomePerTick
			: EconomyConfig.GetPrinterIncome( Tier );

		_timeSinceTick = 0;

		if ( notifyBought )
			RaiseBought();
	}

	// -------------------------------------------------------------------------
	// EDITOR TESTING — auto-fill stats when you drag a prefab into the scene.
	// -------------------------------------------------------------------------

	protected override void OnStart()
	{
		if ( IsProxy )
			return;

		TryAutoInitializeForEditorTest();
	}

	void TryAutoInitializeForEditorTest()
	{
		if ( !string.IsNullOrEmpty( PropId ) )
			return;

		var tier = Tier > 0 ? Tier : 1;
		var id = $"printer_tier{tier}";
		if ( !PropRegistry.TryGetDefinition( id, out var definition ) )
			return;

		var ownerId = OwnerId != Guid.Empty ? OwnerId : Connection.Local?.Id ?? Guid.Empty;

		if ( Components.TryGet<PlaceableProp>( out var prop ) && string.IsNullOrEmpty( prop.PropId ) )
			prop.Initialize( definition, ownerId );

		Initialize( definition, ownerId, notifyBought: false );
	}

	// -------------------------------------------------------------------------
	// PRINT LOOP — runs on the server every EconomyConfig.PrinterTickInterval seconds.
	// -------------------------------------------------------------------------

	protected override void OnFixedUpdate()
	{
		if ( IsProxy )
			return;

		if ( _timeSinceTick < EconomyConfig.PrinterTickInterval )
			return;

		_timeSinceTick = 0;

		if ( !CanPrint() )
			return;

		var income = ZoneManager.Instance is not null
			? ZoneManager.Instance.ApplyPrinterBonus( IncomePerTick )
			: IncomePerTick;

		if ( income <= 0 )
			return;

		EconomyManager.GiveIncome( this, income );
	}

	bool CanPrint()
	{
		if ( OwnerId == Guid.Empty )
			return false;

		if ( !Components.TryGet<PlaceableProp>( out var prop ) )
			return true;

		return prop.Health > 0f && !prop.IsFrozen;
	}

	// -------------------------------------------------------------------------
	// UPGRADE — call later from Shop UI or a tool gun action.
	// -------------------------------------------------------------------------

	public void UpgradeTier()
	{
		if ( Tier >= PrinterAddonBootstrap.MaxTier )
			return;

		Tier++;
		IncomePerTick = EconomyConfig.GetPrinterIncome( Tier );

		if ( Components.TryGet<PlaceableProp>( out var prop ) )
			prop.Tier = Tier;

		RaiseUpgraded();
	}

	// -------------------------------------------------------------------------
	// DESTROY — raid tools will damage PlaceableProp; we fire the hook here too.
	// -------------------------------------------------------------------------

	internal void NotifyDestroyed()
	{
		if ( _destroyEventRaised )
			return;

		_destroyEventRaised = true;
		RaiseDestroyed();
	}

	protected override void OnDestroy()
	{
		NotifyDestroyed();
		base.OnDestroy();
	}

	void RaiseBought()
	{
		OnPrinterBought?.Invoke( this );
		PrinterEvents.RaiseBought( this );
	}

	void RaiseUpgraded()
	{
		OnPrinterUpgraded?.Invoke( this );
		PrinterEvents.RaiseUpgraded( this );
	}

	void RaiseDestroyed()
	{
		OnPrinterDestroyed?.Invoke( this );
		PrinterEvents.RaiseDestroyed( this );
	}
}
