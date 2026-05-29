namespace Sandbox;

public enum GameMenuPage
{
	Hub,
	Spawn,
	Shop,
	Research,
	Weapons,
	Base,
	Bank,
	Settings
}

/// <summary>
/// Facade for menu access from gameplay code. UI should use <see cref="GameMenuHost"/> instance methods.
/// </summary>
public static class GameMenu
{
	static GameMenuHost Host => GameMenuHost.Instance;

	public static GameMenuPage Page => Host?.Page ?? GameMenuPage.Hub;
	public static bool IsOpen => Host?.IsOpen ?? false;
	public static string ToastMessage => Host?.ToastMessage ?? "";

	public static event Action Changed
	{
		add
		{
			if ( Host is not null )
				Host.Changed += value;
		}
		remove
		{
			if ( Host is not null )
				Host.Changed -= value;
		}
	}

	public static void Open() => Host?.Open();
	public static void Close() => Host?.Close();
	public static void Toggle() => Host?.Toggle();
	public static void GoTo( GameMenuPage page ) => Host?.GoTo( page );
	public static void BackToHub() => Host?.BackToHub();
	public static void NotifyToast( string message ) => Host?.NotifyToast( message );
}
