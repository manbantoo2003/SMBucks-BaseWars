namespace Sandbox;

public static class MoneyPickupPhysics
{
	public static void Configure( GameObject entity )
	{
		if ( !entity.IsValid() )
			return;

		if ( entity.Components.TryGet<SphereCollider>( out var sphere ) )
			sphere.IsTrigger = false;

		if ( entity.Components.TryGet<BoxCollider>( out var box ) )
			box.IsTrigger = false;

		if ( !entity.Components.TryGet<Rigidbody>( out var body ) )
		{
			body = entity.Components.Create<Rigidbody>();
			body.Gravity = true;
		}

		body.MotionEnabled = false;
		body.Gravity = false;
		body.LinearDamping = 0.5f;
		body.AngularDamping = 1f;
		body.Locking = new PhysicsLock
		{
			Pitch = true,
			Yaw = true,
			Roll = true
		};
		body.Velocity = Vector3.Zero;
		body.AngularVelocity = Vector3.Zero;
	}
}
