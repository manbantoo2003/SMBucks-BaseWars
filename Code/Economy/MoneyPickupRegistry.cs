namespace Sandbox;

/// <summary>
/// Host-side list of active money piles (avoids full scene scans).
/// </summary>
public static class MoneyPickupRegistry
{
	static readonly List<MoneyPickup> _active = new();

	public static void Register( MoneyPickup pickup )
	{
		if ( pickup is null || _active.Contains( pickup ) )
			return;

		_active.Add( pickup );
	}

	public static void Unregister( MoneyPickup pickup )
	{
		if ( pickup is null )
			return;

		_active.Remove( pickup );
	}

	public static IEnumerable<MoneyPickup> GetNearby( Vector3 position, float radius )
	{
		var radiusSq = radius * radius;
		foreach ( var pickup in _active )
		{
			if ( pickup is null || !pickup.GameObject.IsValid() )
				continue;

			if ( pickup.GameObject.WorldPosition.DistanceSquared( position ) <= radiusSq )
				yield return pickup;
		}
	}

	public static int CountForOwner( Guid ownerId )
	{
		var count = 0;
		foreach ( var pickup in _active )
		{
			if ( pickup is null || !pickup.GameObject.IsValid() )
				continue;

			if ( pickup.SourceOwnerId == ownerId )
				count++;
		}

		return count;
	}
}
