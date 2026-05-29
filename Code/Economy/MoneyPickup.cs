namespace Sandbox;

/// <summary>
/// Physical cash dropped by printers. Anyone can collect within range.
/// </summary>
public sealed class MoneyPickup : Component
{
	[Sync] public int Amount { get; set; }
	[Sync] public Guid SourceOwnerId { get; set; }

	TimeSince _timeSinceSpawn;
	TimeSince _timeSinceStackScan;

	public bool CanCollect => _timeSinceSpawn >= EconomyConfig.MoneyPickupCollectDelay;

	protected override void OnStart()
	{
		MoneyPickupRegistry.Register( this );
		EnsureLabel();
	}

	protected override void OnDestroy()
	{
		MoneyPickupRegistry.Unregister( this );
	}

	public void Initialize( int amount, Guid sourceOwnerId )
	{
		Amount = amount;
		SourceOwnerId = sourceOwnerId;
		_timeSinceSpawn = 0;
		_timeSinceStackScan = 0;
		EnsureLabel();
		UpdateLabel();
	}

	public void AddAmount( int amount )
	{
		if ( amount <= 0 )
			return;

		Amount += amount;
		UpdateScale();
		UpdateLabel();
	}

	protected override void OnFixedUpdate()
	{
		if ( IsProxy )
			return;

		if ( _timeSinceSpawn > EconomyConfig.MoneyPickupLifetime )
		{
			GameObject.Destroy();
			return;
		}

		if ( _timeSinceStackScan > EconomyConfig.MoneyStackScanInterval )
		{
			_timeSinceStackScan = 0;
			MoneyPickupStack.TryMergeNearby( this );
		}

	}

	void EnsureLabel()
	{
		if ( Components.TryGet<MoneyPickupLabel>( out _ ) )
			return;

		Components.Create<MoneyPickupLabel>();
	}

	void UpdateLabel()
	{
		if ( Components.TryGet<MoneyPickupLabel>( out var label ) )
			label.Refresh();
	}

	void UpdateScale()
	{
		if ( IsProxy )
			return;

		var bump = Math.Min( Amount / 500f, 0.35f );
		GameObject.WorldScale = Vector3.One * (0.55f + bump);
		MoneyPickupPlacement.FinalizeSpawn( GameObject );

		if ( Components.TryGet<MoneyPickupLabel>( out var label ) )
			label.Refresh();
	}
}
