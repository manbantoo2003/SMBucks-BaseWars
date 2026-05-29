namespace Sandbox;

/// <summary>
/// Ensures placeable props have dynamic colliders and rigidbodies for sandbox tools.
/// </summary>
public static class PropPhysicsSetup
{
	public static bool UsesPhysics( PropCategory category )
	{
		return category is PropCategory.Defense
			or PropCategory.Printer
			or PropCategory.Turret
			or PropCategory.Utility
			or PropCategory.Structure;
	}

	public static bool WantsMotionOnSpawn( PropDefinition definition, bool hasImpulse )
	{
		if ( hasImpulse )
			return true;

		return definition.Category is PropCategory.Defense
			or PropCategory.Turret
			or PropCategory.Utility
			or PropCategory.Structure;
	}

	public static void Ensure( GameObject entity, PropDefinition definition, bool startMotionEnabled = false )
	{
		if ( !entity.IsValid() || !UsesPhysics( definition.Category ) )
			return;

		foreach ( var box in entity.Components.GetAll<BoxCollider>( FindMode.EverythingInSelf ) )
			box.Static = false;

		foreach ( var sphere in entity.Components.GetAll<SphereCollider>( FindMode.EverythingInSelf ) )
			sphere.IsTrigger = false;

		if ( !entity.Components.TryGet<Rigidbody>( out var body ) )
		{
			body = entity.Components.Create<Rigidbody>();
			body.Gravity = true;
			body.LinearDamping = 0.2f;
			body.AngularDamping = 0.5f;
		}

		body.Gravity = true;
		body.MotionEnabled = startMotionEnabled;
	}
}
