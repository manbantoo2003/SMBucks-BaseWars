namespace Sandbox;

/// <summary>
/// Local player: third-person controller camera + look/move when the hub menu is closed.
/// </summary>
public sealed class LocalPlayerSetup : Component
{
	protected override void OnStart()
	{
		if ( !Network.IsOwner )
			return;

		if ( !Components.TryGet<PlayerController>( out var controller ) )
			return;

		controller.UseCameraControls = true;
		controller.UseLookControls = true;
		controller.UseInputControls = true;
		controller.ThirdPerson = true;
		controller.UseFovFromPreferences = false;
		controller.EnablePressing = false;

		if ( Components.TryGet<PlayerCitizenBody>( out var citizenBody ) )
			citizenBody.EnsureCitizenBody();
	}

	protected override void OnUpdate()
	{
		if ( !Network.IsOwner )
			return;

		if ( !Components.TryGet<PlayerController>( out var controller ) )
			return;

		if ( !Components.TryGet<PlayerCitizenBody>( out var citizenBody ) )
			return;

		citizenBody.EnsureCitizenBody();

		var showBody = controller.ThirdPerson || !controller.HideBodyInFirstPerson;
		citizenBody.SetBodyVisible( showBody );
	}
}
