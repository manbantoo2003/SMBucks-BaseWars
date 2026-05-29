namespace Sandbox;

/// <summary>
/// Q toggles the hub menu. Escape closes it. Restores mouse-look when the menu is closed.
/// </summary>
public sealed class HubMenuInput : Component
{
	protected override void OnStart()
	{
		if ( Game.IsPlaying )
			Mouse.Visibility = MouseVisibility.Hidden;

		EnsureMenuHost();
	}

	void EnsureMenuHost()
	{
		if ( GameMenuHost.Instance is null )
			Components.Create<GameMenuHost>();

		if ( PropCatalog.Instance is null )
			Components.Create<PropCatalog>();
	}

	protected override void OnUpdate()
	{
		if ( !Game.IsPlaying )
			return;

		UiBootstrap.EnsureHud();

		if ( Input.Pressed( "Menu" ) )
			GameMenu.Toggle();

		if ( GameMenu.IsOpen && Input.Pressed( "CloseMenu" ) )
			GameMenu.Close();

		UpdateLocalPlayerInput();
		UpdateMouseMode();
	}

	void UpdateLocalPlayerInput()
	{
		var stats = PlayerStats.Local;
		if ( stats is null || !stats.Components.TryGet<PlayerController>( out var controller ) )
			return;

		var menuOpen = GameMenu.IsOpen;
		controller.UseLookControls = !menuOpen;
		controller.UseCameraControls = !menuOpen;
		controller.UseInputControls = !menuOpen;
	}

	/// <summary>
	/// Hidden = cursor locked, mouse drives camera. Visible = free cursor for menus.
	/// </summary>
	static void UpdateMouseMode()
	{
		Mouse.Visibility = GameMenu.IsOpen ? MouseVisibility.Visible : MouseVisibility.Hidden;
	}
}
