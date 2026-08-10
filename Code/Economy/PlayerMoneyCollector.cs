namespace Sandbox;

/// <summary>
/// Collects nearby money pickups into the player's wallet.
/// </summary>
public sealed class PlayerMoneyCollector : Component
{
	TimeSince _timeSinceScan;

	protected override void OnFixedUpdate()
	{
		if ( IsProxy )
			return;

		if ( _timeSinceScan < 0.15f )
			return;

		_timeSinceScan = 0;

		var radius = EconomyConfig.MoneyPickupCollectRadius;
		var pos = GameObject.WorldPosition;

		foreach ( var pickup in MoneyPickupRegistry.GetNearby( pos, radius ) )
		{
			if ( !pickup.GameObject.IsValid() || !pickup.CanCollect )
				continue;

			RequestCollect( pickup.GameObject.Id );
			break;
		}
	}

	[Rpc.Host]
	void RequestCollect( Guid pickupObjectId )
	{
		var stats = Components.Get<PlayerStats>();
		if ( stats is null )
			return;

		var collectorId = Network.OwnerId;
		var pos = GameObject.WorldPosition;
		var radius = EconomyConfig.MoneyPickupCollectRadius;

		foreach ( var pickup in MoneyPickupRegistry.GetNearby( pos, radius ) )
		{
			if ( pickup.GameObject.Id != pickupObjectId )
				continue;

			if ( !pickup.CanCollect || pickup.Amount <= 0 )
				return;

			var amount = pickup.Amount;
			var sourceOwner = pickup.SourceOwnerId;

			GameManager.Instance?.AddMoney( stats, amount );
			PlayerTally.RecordEarned( stats, amount );
			pickup.GameObject.Destroy();

			if ( sourceOwner != Guid.Empty && sourceOwner != collectorId )
				GameMenu.NotifyToast( $"Stole ${amount}" );
			else
				GameMenu.NotifyToast( $"+${amount}" );

			return;
		}
	}
}
