namespace Sandbox;

/// <summary>
/// Freezes or unfreezes rigidbody props (sandbox weld MVP).
/// </summary>
public sealed class ToolGunTool : Component
{
	protected override void OnUpdate()
	{
		if ( !Network.IsOwner || GameMenu.IsOpen )
			return;

		if ( !Components.TryGet<PlayerToolSelector>( out var selector ) || selector.ActiveTool != PlayerToolMode.ToolGun )
			return;

		if ( Input.Pressed( "Attack1" ) )
			TrySetFrozen( true );

		if ( Input.Pressed( "Attack2" ) )
			TrySetFrozen( false );
	}

	void TrySetFrozen( bool frozen )
	{
		if ( !PlayerToolTrace.TryTraceWorld( this, 512f, out var trace ) )
		{
			GameMenu.NotifyToast( "ToolGun: aim at a prop" );
			return;
		}

		if ( !PropToolRules.TryGetPlaceableFromTrace( trace, out var placeable ) )
			return;

		if ( !PropToolRules.CanUseToolsOn( placeable, Connection.Local ) )
			return;

		var hitObject = SceneTraceUtil.GetGameObject( trace );
		if ( hitObject is null )
			return;

		SetFrozenHost( hitObject, frozen );
	}

	[Rpc.Host]
	void SetFrozenHost( GameObject hitObject, bool frozen )
	{
		if ( !hitObject.IsValid() )
			return;

		var placeable = hitObject.Components.Get<PlaceableProp>( FindMode.InAncestors );
		if ( placeable is null )
		{
			GameMenu.NotifyToast( "ToolGun: not a placeable prop" );
			return;
		}

		if ( !PropToolRules.CanUseToolsOn( placeable, Rpc.Caller ) )
			return;

		placeable.ApplyFrozenState( frozen );
		GameMenu.NotifyToast( frozen ? "ToolGun: frozen" : "ToolGun: unfrozen" );
	}
}
