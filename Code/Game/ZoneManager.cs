namespace Sandbox;

/// <summary>
/// Optional zone bonuses (Phase 7). Stub for future territory rules.
/// </summary>
public sealed class ZoneManager : Component
{
	public static ZoneManager Instance { get; private set; }

	[Property] public float RaidRewardMultiplier { get; set; } = 1f;
	[Property] public float PrinterIncomeMultiplier { get; set; } = 1f;

	protected override void OnAwake()
	{
		Instance = this;
	}

	protected override void OnDestroy()
	{
		if ( Instance == this )
			Instance = null;
	}

	public int ApplyPrinterBonus( int baseIncome ) =>
		(int)(baseIncome * PrinterIncomeMultiplier);

	public int ApplyRaidBonus( int baseReward ) =>
		(int)(baseReward * RaidRewardMultiplier);
}
