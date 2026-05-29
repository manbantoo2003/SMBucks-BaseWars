using System;

namespace Sandbox;

/// <summary>
/// Keeps the local player's controller camera as the main view (third person).
/// </summary>
public sealed class PlayerCameraEvents : Component, PlayerController.IEvents
{
	public void PostCameraSetup( CameraComponent camera )
	{
		if ( !Network.IsOwner || camera is null )
			return;

		camera.Enabled = true;
		camera.IsMainCamera = true;
		camera.Priority = 1000;
	}

	protected override void OnStart()
	{
		if ( !Network.IsOwner )
			return;

		DisableSceneFollowCamera();
	}

	void DisableSceneFollowCamera()
	{
		var scene = GameObject.Scene;
		if ( scene is null )
			return;

		foreach ( var cam in scene.GetAllComponents<CameraComponent>() )
		{
			if ( !cam.GameObject.Name.Contains( "Player Camera", StringComparison.OrdinalIgnoreCase ) )
				continue;

			cam.Enabled = false;
			cam.IsMainCamera = false;
		}
	}
}
