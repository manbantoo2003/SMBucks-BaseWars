namespace Sandbox;

/// <summary>
/// Shared aim-ray traces for PhysGun and ToolGun (camera / crosshair aligned).
/// </summary>
static class PlayerToolTrace
{
	static CameraComponent GetActiveCamera( Scene scene )
	{
		if ( scene is null )
			return null;

		var camera = scene.Camera;
		if ( camera is not null && camera.IsValid() )
			return camera;

		return scene.GetAllComponents<CameraComponent>()
			.FirstOrDefault( c => c.IsValid() && c.IsMainCamera );
	}

	public static bool TryGetAimRay( Component player, out Ray ray )
	{
		ray = default;

		if ( !player.GameObject.IsValid() )
			return false;

		var camera = GetActiveCamera( player.GameObject.Scene );
		if ( camera is not null )
		{
			ray = camera.ScreenPixelToRay( Mouse.Position );
			return true;
		}

		if ( !TryGetEyeRay( player, out var start, out var forward ) )
			return false;

		ray = new Ray( start, forward );
		return true;
	}

	public static bool TryGetEyeRay( Component player, out Vector3 start, out Vector3 forward )
	{
		if ( !player.GameObject.IsValid() )
		{
			start = default;
			forward = Vector3.Forward;
			return false;
		}

		if ( player.Components.TryGet<PlayerController>( out var controller ) )
		{
			start = controller.EyePosition;
			forward = controller.EyeTransform.Rotation.Forward;
			return true;
		}

		var transform = player.GameObject.WorldTransform;
		start = transform.Position + Vector3.Up * 64f;
		forward = transform.Rotation.Forward;
		return true;
	}

	public static bool TryTraceWorld( Component player, float distance, out SceneTraceResult trace )
	{
		trace = default;

		if ( !TryGetAimRay( player, out var ray ) )
			return false;

		trace = SceneTraceUtil.TraceRay( player.GameObject.Scene, ray, distance, player.GameObject );

		if ( !trace.Hit )
			return false;

		var hitObject = SceneTraceUtil.GetGameObject( trace );
		if ( hitObject is null )
			return false;

		if ( HitsLocalPlayer( player, hitObject ) )
			return false;

		return true;
	}

	public static bool HitsLocalPlayer( Component player, GameObject hit )
	{
		if ( hit == player.GameObject )
			return true;

		var self = player.Components.Get<PlayerStats>();
		if ( self is null )
			return false;

		var hitStats = hit.Components.Get<PlayerStats>( FindMode.InAncestors );
		return hitStats is not null && hitStats == self;
	}
}
