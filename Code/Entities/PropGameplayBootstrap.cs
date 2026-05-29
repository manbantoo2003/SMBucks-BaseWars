namespace Sandbox;

/// <summary>
/// Attaches gameplay components to visual-only browser prefabs at spawn time.
/// </summary>
public static class PropGameplayBootstrap
{
	public static void Ensure( GameObject entity, PropDefinition definition, bool autoAttach, bool startMotionEnabled = false )
	{
		if ( !entity.IsValid() || !autoAttach )
		{
			PropPhysicsSetup.Ensure( entity, definition, startMotionEnabled );
			return;
		}

		EnsureCollider( entity, definition );

		if ( !entity.Components.TryGet<PlaceableProp>( out _ ) )
			entity.Components.Create<PlaceableProp>();

		if ( definition.Category == PropCategory.Printer && !entity.Components.TryGet<MoneyPrinter>( out _ ) )
			entity.Components.Create<MoneyPrinter>();

		if ( definition.Category == PropCategory.Turret )
		{
			if ( !entity.Components.TryGet<Turret>( out _ ) )
				entity.Components.Create<Turret>();

			if ( !entity.Components.TryGet<TurretUpgrade>( out _ ) )
				entity.Components.Create<TurretUpgrade>();
		}

		var motion = PropPhysicsSetup.WantsMotionOnSpawn( definition, startMotionEnabled );
		PropPhysicsSetup.Ensure( entity, definition, motion );
	}

	static void EnsureCollider( GameObject entity, PropDefinition definition )
	{
		if ( entity.Components.TryGet<BoxCollider>( out _ ) || entity.Components.TryGet<SphereCollider>( out _ ) )
			return;

		var size = 32f + definition.Tier * 8f;
		var collider = entity.Components.Create<BoxCollider>();
		collider.Scale = new Vector3( size, size, size );
		collider.Center = Vector3.Up * (size * 0.5f);
		collider.Static = false;
	}
}
