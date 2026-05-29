namespace Sandbox;

/// <summary>
/// Upgrade an owned turret to the next tier in place.
/// </summary>
public sealed class TurretUpgrade : Component
{
	[Rpc.Host]
	public void RequestUpgrade( Guid ownerId )
	{
		if ( !Components.TryGet<PlaceableProp>( out var prop ) )
			return;

		if ( prop.OwnerId != ownerId )
			return;

		if ( !Components.TryGet<Turret>( out var turret ) )
			return;

		var nextTier = turret.Tier + 1;
		if ( nextTier > 3 )
			return;

		var nextId = $"turret_tier{nextTier}";
		if ( !PropRegistry.TryGet( nextId, out var definition ) )
			return;

		var stats = GameManager.Instance?.GetPlayer( ownerId );
		if ( stats is null )
			return;

		if ( !PropPurchaseRules.CanPurchase( stats, definition ) )
			return;

		var upgradeCost = definition.Cost / 2;
		if ( !GameManager.Instance.TrySpend( stats, upgradeCost ) )
			return;

		prop.Initialize( definition, ownerId );
		turret.Initialize( definition, ownerId );
	}
}
