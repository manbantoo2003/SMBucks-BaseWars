namespace Sandbox;

/// <summary>
/// Pulls rigidbody props toward a hold point in front of the player (host-authoritative).
/// </summary>
public sealed class PhysGunTool : Component
{
	Rigidbody _hostGrabbedBody;
	Vector3 _hostHoldPosition;
	bool _isGrabbing;

	protected override void OnUpdate()
	{
		if ( !Network.IsOwner || GameMenu.IsOpen )
			return;

		if ( !Components.TryGet<PlayerToolSelector>( out var selector ) || selector.ActiveTool != PlayerToolMode.PhysGun )
		{
			ReleaseGrab();
			return;
		}

		if ( Input.Down( "Attack1" ) && !_isGrabbing )
			TryGrab();

		if ( Input.Released( "Attack1" ) )
			ReleaseGrab();

		if ( _isGrabbing )
			UpdateHoldPoint();
	}

	protected override void OnFixedUpdate()
	{
		if ( !Networking.IsHost )
			return;

		if ( _hostGrabbedBody is null || !_hostGrabbedBody.IsValid() )
			return;

		var delta = _hostHoldPosition - _hostGrabbedBody.WorldPosition;
		if ( delta.Length > 0.01f )
			_hostGrabbedBody.Velocity = delta * 12f;
	}

	void TryGrab()
	{
		if ( !PlayerToolTrace.TryTraceWorld( this, 512f, out var trace ) )
			return;

		if ( !PropToolRules.TryGetPlaceableFromTrace( trace, out var placeable ) )
			return;

		if ( !PropToolRules.CanGrab( placeable, Connection.Local ) )
			return;

		var hitObject = SceneTraceUtil.GetGameObject( trace );
		if ( hitObject is null )
			return;

		var body = hitObject.Components.Get<Rigidbody>( FindMode.InAncestors );
		if ( body is null )
		{
			GameMenu.NotifyToast( "PhysGun: no physics on target" );
			return;
		}

		UpdateHoldPoint();
		GrabHost( hitObject, _hostHoldPosition );
		_isGrabbing = true;
		GameMenu.NotifyToast( "PhysGun: grabbed" );
	}

	void UpdateHoldPoint()
	{
		if ( !PlayerToolTrace.TryGetAimRay( this, out var ray ) )
			return;

		_hostHoldPosition = ray.Position + ray.Forward * 120f;

		if ( _isGrabbing )
			UpdateGrabHost( _hostHoldPosition );
	}

	void ReleaseGrab()
	{
		if ( !_isGrabbing )
			return;

		_isGrabbing = false;
		ReleaseHost();
	}

	[Rpc.Host]
	void GrabHost( GameObject hitObject, Vector3 holdPosition )
	{
		if ( !hitObject.IsValid() )
			return;

		var placeable = hitObject.Components.Get<PlaceableProp>( FindMode.InAncestors );
		if ( placeable is null || !PropToolRules.CanGrab( placeable, Rpc.Caller ) )
			return;

		var body = hitObject.Components.Get<Rigidbody>( FindMode.InAncestors );
		if ( body is null )
			return;

		_hostGrabbedBody = body;
		_hostHoldPosition = holdPosition;
		body.MotionEnabled = true;
	}

	[Rpc.Host]
	void UpdateGrabHost( Vector3 holdPosition )
	{
		_hostHoldPosition = holdPosition;
	}

	[Rpc.Host]
	void ReleaseHost()
	{
		_hostGrabbedBody = null;
	}
}
