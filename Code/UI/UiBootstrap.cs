namespace Sandbox;

/// <summary>
/// Ensures the scene UI (ScreenPanel + GameHud + scoreboard) exists and is enabled at runtime.
/// </summary>
public static class UiBootstrap
{
	const string TallyObjectName = "Tally";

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
			// Skip the scoreboard child — it owns its own panel and must not become the HUD.
			hud = ui.Children.FirstOrDefault( c => c.Name != TallyObjectName );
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

		EnsureTallyBoard( ui );
	}

	/// <summary>
	/// The scoreboard lives on its own child so it gets a root panel independent of the HUD.
	/// basewars.scene ships one; this recreates it for scenes that do not.
	/// </summary>
	static void EnsureTallyBoard( GameObject ui )
	{
		var tally = ui.Children.FirstOrDefault( c => c.Name == TallyObjectName );
		if ( !tally.IsValid() )
		{
			tally = new GameObject
			{
				Name = TallyObjectName,
				Parent = ui
			};
		}

		tally.Enabled = true;

		if ( !tally.Components.TryGet<TallyBoardPanel>( out var panel ) )
			panel = tally.Components.Create<TallyBoardPanel>();

		panel.Enabled = true;
	}
}
