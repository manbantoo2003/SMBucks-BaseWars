namespace Sandbox;

/// <summary>
/// Hub menu state on a scene component (hotload-safe; avoid static calls from Razor).
/// </summary>
public sealed class GameMenuHost : Component
{
	public static GameMenuHost Instance { get; private set; }

	public GameMenuPage Page { get; private set; } = GameMenuPage.Hub;
	public bool IsOpen { get; private set; }
	public string ToastMessage { get; private set; } = "";

	public event Action Changed;

	protected override void OnAwake()
	{
		Instance = this;
	}

	protected override void OnDestroy()
	{
		if ( Instance == this )
			Instance = null;
	}

	public void Open()
	{
		IsOpen = true;
		Page = GameMenuPage.Hub;
		NotifyChanged();
	}

	public void Close()
	{
		IsOpen = false;
		Page = GameMenuPage.Hub;
		NotifyChanged();
	}

	public void Toggle()
	{
		if ( IsOpen )
			Close();
		else
			Open();
	}

	public void GoTo( GameMenuPage page )
	{
		Page = page;
		NotifyChanged();
	}

	public void BackToHub()
	{
		Page = GameMenuPage.Hub;
		NotifyChanged();
	}

	public void NotifyToast( string message )
	{
		ToastMessage = message;
		NotifyChanged();
	}

	void NotifyChanged() => Changed?.Invoke();
}
