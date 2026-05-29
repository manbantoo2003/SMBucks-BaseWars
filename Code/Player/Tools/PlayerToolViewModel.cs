namespace Sandbox;

/// <summary>
/// Shows tool meshes from Prop Catalog prefabs (assign Phys Gun / Tool Gun prefab on Game Systems).
/// Gameplay stays on <see cref="PhysGunTool"/> and <see cref="ToolGunTool"/> on the player.
/// </summary>
public sealed class PlayerToolViewModel : Component
{
	[Property] public PrefabFile PhysGunPrefab { get; set; }
	[Property] public PrefabFile ToolGunPrefab { get; set; }
	[Property] public Vector3 HoldLocalPosition { get; set; } = new( 14f, 8f, 18f );
	[Property] public Vector3 HoldLocalRotation { get; set; }
	[Property] public float HoldScale { get; set; } = 1f;

	GameObject _holdPoint;
	GameObject _physGunVisual;
	GameObject _toolGunVisual;

	protected override void OnStart()
	{
		if ( !Network.IsOwner )
			return;

		BuildModels();

		if ( Components.TryGet<PlayerToolSelector>( out var selector ) )
		{
			ApplyTool( selector.ActiveTool );
			PlayerToolSelector.Changed += OnToolChanged;
		}
	}

	protected override void OnDestroy()
	{
		PlayerToolSelector.Changed -= OnToolChanged;
	}

	void OnToolChanged( PlayerToolMode mode ) => ApplyTool( mode );

	void BuildModels()
	{
		var body = GameObject.Children.FirstOrDefault( c => c.Name == "Body" ) ?? GameObject;
		EnsureHoldPoint( body );
		DestroyLegacyToolChildren();

		var catalog = PropCatalog.Instance;
		var physPrefab = PhysGunPrefab ?? catalog?.ResolvePhysGunToolPrefab();
		var toolPrefab = ToolGunPrefab ?? catalog?.ResolveToolGunToolPrefab();

		if ( physPrefab is null )
			Log.Warning( "PlayerToolViewModel: no PhysGun prefab — check prefabs/tools/physgun_tool.prefab or assign on Prop Catalog." );

		if ( toolPrefab is null )
			Log.Warning( "PlayerToolViewModel: no ToolGun prefab — check prefabs/tools/toolgun_tool.prefab or assign on Prop Catalog." );

		_physGunVisual = AttachToolVisual( "ToolVisual_PhysGun", physPrefab );
		_toolGunVisual = AttachToolVisual( "ToolVisual_ToolGun", toolPrefab );
	}

	void EnsureHoldPoint( GameObject body )
	{
		_holdPoint = body.Children.FirstOrDefault( c => c.Name == "ToolHold" );
		if ( _holdPoint.IsValid() )
		{
			_holdPoint.LocalPosition = HoldLocalPosition;
			_holdPoint.LocalRotation = GetHoldRotation();
			_holdPoint.LocalScale = Vector3.One * HoldScale;
			return;
		}

		_holdPoint = Scene.CreateObject( true );
		_holdPoint.Name = "ToolHold";
		_holdPoint.SetParent( body );
		_holdPoint.LocalPosition = HoldLocalPosition;
		_holdPoint.LocalRotation = GetHoldRotation();
		_holdPoint.LocalScale = Vector3.One * HoldScale;
	}

	Rotation GetHoldRotation()
		=> Rotation.From( HoldLocalRotation.x, HoldLocalRotation.y, HoldLocalRotation.z );

	void DestroyLegacyToolChildren()
	{
		foreach ( var child in _holdPoint.Children.ToArray() )
		{
			if ( child.Name.StartsWith( "ToolModel_", StringComparison.Ordinal )
				|| child.Name.StartsWith( "ToolVisual_", StringComparison.Ordinal ) )
				child.Destroy();
		}
	}

	GameObject AttachToolVisual( string slotName, PrefabFile prefab )
	{
		var existing = _holdPoint.Children.FirstOrDefault( c => c.Name == slotName );
		if ( existing.IsValid() )
			existing.Destroy();

		if ( prefab is null )
			return null;

		var prefabScene = SceneUtility.GetPrefabScene( prefab );
		if ( prefabScene is null )
		{
			Log.Warning( $"PlayerToolViewModel: could not load prefab scene for {slotName}." );
			return null;
		}

		var visual = prefabScene.Clone( new Transform() );
		visual.Name = slotName;
		visual.SetParent( _holdPoint );
		visual.LocalPosition = Vector3.Zero;
		visual.LocalRotation = Rotation.Identity;
		visual.LocalScale = Vector3.One;
		visual.Enabled = false;

		StripGameplayComponents( visual );
		Log.Info( $"PlayerToolViewModel: attached {prefab.ResourcePath} as {slotName}" );
		return visual;
	}

	/// <summary>
	/// Prefab is visual only — disable physics/scripts so our PhysGunTool/ToolGunTool stay in control.
	/// </summary>
	static void StripGameplayComponents( GameObject root )
	{
		foreach ( var comp in root.Components.GetAll<Component>( FindMode.EverythingInDescendants ) )
		{
			if ( comp is ModelRenderer or SkinnedModelRenderer )
				continue;

			comp.Enabled = false;
		}
	}

	void ApplyTool( PlayerToolMode mode )
	{
		if ( _physGunVisual.IsValid() )
			_physGunVisual.Enabled = mode == PlayerToolMode.PhysGun;

		if ( _toolGunVisual.IsValid() )
			_toolGunVisual.Enabled = mode == PlayerToolMode.ToolGun;
	}
}
