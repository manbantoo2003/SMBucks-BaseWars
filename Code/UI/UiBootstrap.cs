namespace Sandbox;

/// <summary>
/// Ensures the scene UI (ScreenPanel + GameHud) exists and is enabled at runtime.
/// </summary>
public static class UiBootstrap
{
	public static void EnsureHud()
	{
		if ( !Game.IsPlaying )
			return;

		var scene = Game.ActiveScene;
		if ( scene is null )
			return;

		var ui = scene.Directory.FindByName( "UI" ).FirstOrDefault();
		if ( !ui.IsValid() )
		{
			Log.Warning( "UiBootstrap: Add a UI object with ScreenPanel and GameHud to basewars.scene." );
			return;
		}

		ui.Enabled = true;

		if ( !ui.Components.TryGet<ScreenPanel>( out _ ) )
			ui.Components.Create<ScreenPanel>();

		var hud = ui.Children.FirstOrDefault( c => c.Name == "HUD" );
		if ( !hud.IsValid() )
		{
			hud = ui.Children.FirstOrDefault();
			if ( !hud.IsValid() )
			{
				Log.Warning( "UiBootstrap: UI object has no HUD child." );
				return;
			}
		}

		hud.Enabled = true;

		if ( !hud.Components.TryGet<GameHud>( out var gameHud ) )
			gameHud = hud.Components.Create<GameHud>();

		gameHud.Enabled = true;
	}
}
