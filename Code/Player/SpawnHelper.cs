namespace Sandbox;

/// <summary>
/// Snaps spawn transforms onto map geometry so players don't spawn in void (black screen).
/// </summary>
public static class SpawnHelper
{
	public static Transform GetSpawnTransform( SpawnPoint spawn )
		=> SnapToGround( spawn.WorldPosition, spawn.WorldRotation );

	public static Transform GetSpawnTransform( Transform fallback )
	{
		var map = Game.ActiveScene?.GetAllComponents<MapInstance>().FirstOrDefault();
		if ( map is not null && map.IsLoaded )
		{
			var center = map.Bounds.Center;
			Log.Info( $"No spawn points — using map center {center}" );
			return SnapToGround( center, Rotation.Identity );
		}

		return SnapToGround( fallback.Position, fallback.Rotation );
	}

	static Transform SnapToGround( Vector3 position, Rotation rotation )
	{
		var scene = Game.ActiveScene;
		if ( scene is null )
			return new Transform( position, rotation );

		SceneTraceResult trace = SceneTraceUtil.TraceRay(
			scene,
			position + Vector3.Up * 4096f,
			position - Vector3.Up * 8192f );

		if ( trace.Hit )
		{
			position = trace.HitPosition + Vector3.Up * 16f;
		}
		else
		{
			var map = scene.GetAllComponents<MapInstance>().FirstOrDefault();
			if ( map is not null && map.IsLoaded )
				position = map.Bounds.Center + Vector3.Up * 64f;
		}

		return new Transform( position, rotation );
	}
}
