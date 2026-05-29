namespace Sandbox;

/// <summary>
/// Safe money storage unlocked by money_bank research. Not lost on death.
/// </summary>
public sealed class PlayerBankBalance : Component
{
	public const string BankResearchId = "money_bank";

	[Sync] public int BankBalance { get; set; }

	public static bool IsBankUnlocked( PlayerStats stats )
		=> PlayerResearch.HasCompleted( stats, BankResearchId );

	[Rpc.Host]
	public void RequestDepositAll()
	{
		var stats = Components.Get<PlayerStats>();
		if ( stats is null || !IsBankUnlocked( stats ) )
			return;

		var amount = stats.Money;
		if ( amount <= 0 || GameManager.Instance is null )
			return;

		if ( !GameManager.Instance.TrySpend( stats, amount ) )
			return;

		BankBalance += amount;
		GameMenu.NotifyToast( $"Deposited ${amount}" );
	}

	[Rpc.Host]
	public void RequestWithdrawAll()
	{
		var stats = Components.Get<PlayerStats>();
		if ( stats is null || !IsBankUnlocked( stats ) || GameManager.Instance is null )
			return;

		if ( BankBalance <= 0 )
			return;

		var amount = BankBalance;
		BankBalance = 0;
		GameManager.Instance.AddMoney( stats, amount );
		GameMenu.NotifyToast( $"Withdrew ${amount}" );
	}

	[Rpc.Host]
	public void RequestDeposit( int amount )
	{
		var stats = Components.Get<PlayerStats>();
		if ( stats is null || !IsBankUnlocked( stats ) || amount <= 0 || GameManager.Instance is null )
			return;

		if ( !GameManager.Instance.TrySpend( stats, amount ) )
			return;

		BankBalance += amount;
		GameMenu.NotifyToast( $"Deposited ${amount}" );
	}
}
