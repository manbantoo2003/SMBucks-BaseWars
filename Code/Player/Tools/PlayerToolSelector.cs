namespace Sandbox;

/// <summary>
/// Scroll-wheel and slot keys cycle active sandbox tool (owner client only).
/// </summary>
public sealed class PlayerToolSelector : Component
{
	public static event Action<PlayerToolMode> Changed;

	public PlayerToolMode ActiveTool { get; set; } = PlayerToolMode.Hands;

	static readonly PlayerToolMode[] ToolOrder =
	{
		PlayerToolMode.Hands,
		PlayerToolMode.PhysGun,
		PlayerToolMode.ToolGun
	};

	protected override void OnUpdate()
	{
		if ( !Network.IsOwner || GameMenu.IsOpen )
			return;

		if ( Input.Pressed( "Slot1" ) )
			SetActiveTool( PlayerToolMode.Hands );

		if ( Input.Pressed( "Slot2" ) )
			SetActiveTool( PlayerToolMode.PhysGun );

		if ( Input.Pressed( "Slot3" ) )
			SetActiveTool( PlayerToolMode.ToolGun );

		if ( Input.MouseWheel.y > 0f || Input.Pressed( "SlotNext" ) )
			CycleTool( 1 );

		if ( Input.MouseWheel.y < 0f || Input.Pressed( "SlotPrev" ) )
			CycleTool( -1 );
	}

	public void SetActiveTool( PlayerToolMode mode )
	{
		if ( !Network.IsOwner )
			return;

		if ( ActiveTool == mode )
			return;

		ActiveTool = mode;
		Changed?.Invoke( mode );
		GameMenu.NotifyToast( $"Tool: {GetToolLabel( mode )}" );
	}

	void CycleTool( int direction )
	{
		var index = Array.IndexOf( ToolOrder, ActiveTool );
		if ( index < 0 )
			index = 0;

		index = (index + direction + ToolOrder.Length) % ToolOrder.Length;
		SetActiveTool( ToolOrder[index] );
	}

	public static bool IsHands( PlayerToolMode mode ) => mode == PlayerToolMode.Hands;

	static string GetToolLabel( PlayerToolMode mode ) => mode switch
	{
		PlayerToolMode.PhysGun => "PhysGun",
		PlayerToolMode.ToolGun => "ToolGun",
		_ => "Hands"
	};
}
