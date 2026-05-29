namespace Sandbox;

/// <summary>
/// Small $ label slightly above the money mesh (child object — no physics interaction).
/// </summary>
public sealed class MoneyPickupLabel : Component
{
	[Property] public float LabelGap { get; set; } = 3f;
	[Property] public float TextSize { get; set; } = 12f;
	[Property] public float TextScale { get; set; } = 0.06f;
	[Property] public float ShowDistance { get; set; } = 512f;

	GameObject _labelAnchor;
	TextRenderer _text;
	MoneyPickup _pickup;
	int _lastAmount = -1;

	protected override void OnStart()
	{
		_pickup = Components.Get<MoneyPickup>();
		EnsureAnchor();
		Refresh();
	}

	protected override void OnUpdate()
	{
		if ( _pickup is null || !_pickup.GameObject.IsValid() )
			return;

		if ( _pickup.Amount != _lastAmount )
			Refresh();

		UpdateAnchorHeight();
		UpdateVisibility();
		BillboardAnchor();
	}

	public void Refresh()
	{
		EnsureAnchor();
		if ( _text is null || _pickup is null )
			return;

		_lastAmount = _pickup.Amount;
		_text.TextScope = new TextRendering.Scope(
			$"${_pickup.Amount}",
			Color.FromBytes( 140, 230, 150 ),
			TextSize,
			"Poppins",
			600 );
	}

	void EnsureAnchor()
	{
		if ( _labelAnchor.IsValid() && _text is not null && _text.IsValid() )
			return;

		_labelAnchor = GameObject.Children.FirstOrDefault( c => c.Name == "MoneyLabel" );
		if ( !_labelAnchor.IsValid() )
		{
			_labelAnchor = Scene.CreateObject( true );
			_labelAnchor.Name = "MoneyLabel";
			_labelAnchor.SetParent( GameObject );
		}

		_labelAnchor.LocalRotation = Rotation.Identity;

		if ( !_labelAnchor.Components.TryGet<TextRenderer>( out _text ) )
			_text = _labelAnchor.Components.Create<TextRenderer>();

		_text.Scale = TextScale;
	}

	void UpdateAnchorHeight()
	{
		if ( !_labelAnchor.IsValid() )
			return;

		_labelAnchor.LocalPosition = Vector3.Up * MoneyPickupPlacement.GetLabelOffset( GameObject, LabelGap );
	}

	void UpdateVisibility()
	{
		if ( _text is null )
			return;

		var show = false;
		var local = PlayerStats.Local;
		if ( local is not null && local.GameObject.IsValid() )
		{
			var dist = Vector3.DistanceBetween( local.GameObject.WorldPosition, GameObject.WorldPosition );
			show = dist <= ShowDistance;
		}

		_text.Enabled = show;
	}

	void BillboardAnchor()
	{
		if ( !_labelAnchor.IsValid() )
			return;

		var camera = Scene?.Camera;
		if ( camera is null )
			return;

		var labelPos = _labelAnchor.WorldPosition;
		var dir = (camera.WorldPosition - labelPos).Normal;
		if ( dir.Length > 0.01f )
			_labelAnchor.WorldRotation = Rotation.LookAt( dir, Vector3.Up );
	}
}
