namespace Sandbox;

/// <summary>
/// Spawn positioning for printer cash — center sits on surfaces using collider/model half-height.
/// </summary>
public static class MoneyPickupPlacement
{
	const float EjectForward = 14f;
	const float EjectSideJitter = 6f;
	const float SurfacePad = 0.5f;
	const float TraceLift = 48f;
	const float TraceDepth = 128f;
	const float LabelGap = 3f;
	const float DefaultRestHalfHeight = 5f;

	public static Transform ComputePrinterEject( MoneyPrinter printer )
	{
		var go = printer.GameObject;
		var world = go.WorldTransform;
		var forward = world.Rotation.Forward;
		var right = world.Rotation.Right;

		var eject = world.Position
			+ forward * EjectForward
			+ right * Random.Shared.Float( -EjectSideJitter, EjectSideJitter )
			+ Vector3.Up * 2f;

		world.Position = SnapToSurface( go.Scene, eject, go, DefaultRestHalfHeight + SurfacePad );
		world.Rotation = Rotation.FromYaw( world.Rotation.Yaw() );
		return world;
	}

	public static void FinalizeSpawn( GameObject entity, GameObject ignoreHierarchy = null )
	{
		if ( !entity.IsValid() )
			return;

		var half = GetRestHalfHeight( entity );
		entity.WorldPosition = SnapToSurface( entity.Scene, entity.WorldPosition, ignoreHierarchy, half + SurfacePad );
		entity.WorldRotation = Rotation.FromYaw( entity.WorldRotation.Yaw() );

		if ( !entity.Components.TryGet<Rigidbody>( out var body ) )
			return;

		body.Locking = new PhysicsLock
		{
			Pitch = true,
			Yaw = true,
			Roll = true
		};
		body.Velocity = Vector3.Zero;
		body.AngularVelocity = Vector3.Zero;
		body.MotionEnabled = false;
		body.Gravity = false;
	}

	public static float GetLabelOffset( GameObject pickup, float gap = LabelGap )
		=> GetRestHalfHeight( pickup ) + gap;

	public static float GetRestHalfHeight( GameObject go )
	{
		var half = DefaultRestHalfHeight;

		if ( go.Components.TryGet<SphereCollider>( out var sphere ) )
		{
			var s = go.WorldScale;
			var scale = Math.Max( Math.Max( s.x, s.y ), s.z );
			half = sphere.Radius * scale;
		}

		if ( go.Components.TryGet<ModelRenderer>( out var renderer ) && renderer.Model is not null )
		{
			var bounds = renderer.Model.Bounds;
			var ext = bounds.Size * go.WorldScale;
			half = Math.Max( half, ext.z * 0.5f );
			half = Math.Max( half, ext.y * 0.5f );
		}

		return half;
	}

	static Vector3 SnapToSurface( Scene scene, Vector3 near, GameObject ignore, float centerClearance )
	{
		if ( scene is null )
			return near;

		var start = near + Vector3.Up * TraceLift;
		var end = near - Vector3.Up * TraceDepth;
		var trace = SceneTraceUtil.TraceRay( scene, start, end, ignore );

		if ( !trace.Hit )
			return near;

		return trace.HitPosition + trace.Normal * centerClearance;
	}
}
