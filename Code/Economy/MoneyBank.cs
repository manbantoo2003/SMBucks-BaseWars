namespace Sandbox;

/// <summary>
/// Vault prop that stores a portion of player money (Phase 7 stub).
/// </summary>
public sealed class MoneyBank : Component
{
	[Sync] public Guid OwnerId { get; set; }
	[Sync] public int StoredMoney { get; set; }

	[Rpc.Host]
	public void Deposit( Guid ownerId, int amount )
	{
		if ( OwnerId != ownerId || amount <= 0 )
			return;

		var stats = GameManager.Instance?.GetPlayer( ownerId );
		if ( stats is null )
			return;

		if ( !GameManager.Instance.TrySpend( stats, amount ) )
			return;

		StoredMoney += amount;
	}

	[Rpc.Host]
	public void Withdraw( Guid ownerId, int amount )
	{
		if ( OwnerId != ownerId || amount <= 0 || StoredMoney < amount )
			return;

		var stats = GameManager.Instance?.GetPlayer( ownerId );
		if ( stats is null )
			return;

		StoredMoney -= amount;
		GameManager.Instance.AddMoney( stats, amount );
	}
}
