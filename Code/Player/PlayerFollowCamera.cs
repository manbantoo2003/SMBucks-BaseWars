namespace Sandbox;

/// <summary>
/// Follows the local player in third or first person. PlayerController handles mouse look and movement.
/// Press V to toggle first/third person (View input action).
/// </summary>
public sealed class PlayerFollowCamera : Component
{
	[Property] public float ThirdPersonDistance { get; set; } = 220f;

	CameraComponent _camera;

	protected override void OnAwake()
	{
		_camera = Components.GetOrCreate<CameraComponent>();
		_camera.Enabled = true;
		_camera.IsMainCamera = true;
		_camera.Priority = 100;
		_camera.FieldOfView = 70f;
		_camera.ZFar = 50000f;
		_camera.ZNear = 10f;
		_camera.BackgroundColor = new Color( 0.2f, 0.35f, 0.5f );
	}

	protected override void OnUpdate()
	{
		if ( _camera is null )
			return;

		_camera.Enabled = true;
		_camera.IsMainCamera = true;

		var stats = FindLocalPlayer();
		if ( stats is null || !stats.Components.TryGet<PlayerController>( out var controller ) )
		{
			LookAtMapCenter();
			return;
		}

		if ( controller.ThirdPerson )
			UpdateThirdPerson( controller );
		else
			UpdateFirstPerson( controller );
	}

	void UpdateThirdPerson( PlayerController controller )
	{
		var eye = controller.EyePosition;
		var eyeRot = controller.EyeTransform.Rotation;

		WorldPosition = eye + eyeRot.Backward * ThirdPersonDistance;
		WorldRotation = Rotation.LookAt( eye - WorldPosition );
	}

	void UpdateFirstPerson( PlayerController controller )
	{
		WorldPosition = controller.EyePosition;
		WorldRotation = controller.EyeTransform.Rotation;
	}

	void LookAtMapCenter()
	{
		var map = Scene.GetAllComponents<MapInstance>().FirstOrDefault();
		if ( map is not null && map.IsLoaded )
		{
			var center = map.Bounds.Center;
			WorldPosition = center + new Vector3( 300f, 300f, 200f );
			WorldRotation = Rotation.LookAt( center - WorldPosition );
			return;
		}

		WorldPosition = new Vector3( 0, 0, 256f );
		WorldRotation = Rotation.LookAt( Vector3.Zero - WorldPosition );
	}

	static PlayerStats FindLocalPlayer()
	{
		return Game.ActiveScene?.GetAllComponents<PlayerStats>()
			.FirstOrDefault( x => x.Network.IsOwner );
	}
}
