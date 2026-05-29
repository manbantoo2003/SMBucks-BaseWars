namespace Sandbox;

/// <summary>
/// Centralized scene/physics traces with explicit <see cref="SceneTraceResult"/> typing.
/// </summary>
public static class SceneTraceUtil
{
	public static SceneTraceResult TraceRay( Scene scene, Vector3 from, Vector3 to, GameObject ignoreHierarchy = null )
	{
		var trace = scene.Trace.Ray( from, to )
			.UseHitPosition( true )
			.UsePhysicsWorld( true );

		if ( ignoreHierarchy.IsValid() )
			trace = trace.IgnoreGameObjectHierarchy( ignoreHierarchy );

		return trace.Run();
	}

	public static SceneTraceResult TraceRay( Scene scene, Ray ray, float distance, GameObject ignoreHierarchy = null )
	{
		var trace = scene.Trace.Ray( ray, distance )
			.UseHitPosition( true )
			.UsePhysicsWorld( true );

		if ( ignoreHierarchy.IsValid() )
			trace = trace.IgnoreGameObjectHierarchy( ignoreHierarchy );

		return trace.Run();
	}

	public static GameObject GetGameObject( SceneTraceResult trace )
		=> trace.Collider?.GameObject ?? trace.GameObject;
}
