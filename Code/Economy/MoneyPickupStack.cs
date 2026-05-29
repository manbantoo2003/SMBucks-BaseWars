namespace Sandbox;

public static class MoneyPickupStack
{
	public static bool TryMergeOnSpawn( Scene scene, Vector3 position, int amount, Guid sourceOwnerId, out MoneyPickup mergedInto )
	{
		mergedInto = null;

		if ( scene is null || amount <= 0 )
			return false;

		var radius = EconomyConfig.MoneyStackRadius;
		MoneyPickup best = null;
		var bestDistSq = radius * radius;

		foreach ( var pickup in MoneyPickupRegistry.GetNearby( position, radius ) )
		{
			if ( pickup.SourceOwnerId != sourceOwnerId )
				continue;

			var distSq = pickup.GameObject.WorldPosition.DistanceSquared( position );
			if ( distSq > bestDistSq )
				continue;

			bestDistSq = distSq;
			best = pickup;
		}

		if ( best is null )
			return false;

		best.AddAmount( amount );
		mergedInto = best;
		return true;
	}

	public static void TryMergeNearby( MoneyPickup pile )
	{
		if ( pile is null || !pile.GameObject.IsValid() || pile.IsProxy )
			return;

		var pos = pile.GameObject.WorldPosition;
		var radius = EconomyConfig.MoneyStackRadius;

		foreach ( var other in MoneyPickupRegistry.GetNearby( pos, radius ).ToArray() )
		{
			if ( other == pile || !other.GameObject.IsValid() )
				continue;

			if ( other.SourceOwnerId != pile.SourceOwnerId )
				continue;

			pile.AddAmount( other.Amount );
			other.GameObject.Destroy();
		}
	}
}
