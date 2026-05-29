namespace Sandbox;

public static class MoneyPickupBootstrap
{
	public static void Ensure( GameObject entity, bool autoAttach )
	{
		if ( !entity.IsValid() )
			return;

		if ( autoAttach && !entity.Components.TryGet<MoneyPickup>( out _ ) )
			entity.Components.Create<MoneyPickup>();

		if ( !entity.Components.TryGet<SphereCollider>( out var sphere ) )
		{
			sphere = entity.Components.Create<SphereCollider>();
			sphere.Radius = 10f;
		}

		sphere.IsTrigger = false;

		MoneyPickupPhysics.Configure( entity );
	}
}
