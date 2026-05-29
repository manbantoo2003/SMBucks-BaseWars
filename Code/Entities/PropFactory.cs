namespace Sandbox;

/// <summary>
/// Spawns props from built-in dev models when prefab files are missing or fail to load.
/// </summary>
public static class PropFactory
{
	const string BoxModel = "models/dev/box.vmdl";
	const string PlaneModel = "models/dev/plane.vmdl";

	public static bool CanBuild( PropDefinition definition )
		=> ResolveModelPath( definition ) is not null;

	public static string ResolveModelPath( PropDefinition definition )
	{
		if ( !string.IsNullOrEmpty( definition.ModelPath ) )
		{
			var model = Model.Load( definition.ModelPath );
			if ( model is not null && model.IsValid )
				return definition.ModelPath;
		}

		foreach ( var path in GetCandidatePaths( definition ) )
		{
			var model = Model.Load( path );
			if ( model is not null && model.IsValid )
				return path;
		}

		return null;
	}

	static string[] GetCandidatePaths( PropDefinition definition )
	{
		return definition.Category switch
		{
			PropCategory.Printer => new[] { BoxModel },
			PropCategory.Turret => new[] { BoxModel, PlaneModel },
			_ => new[] { BoxModel, PlaneModel }
		};
	}

	public static GameObject Spawn( Scene scene, PropDefinition definition, Transform transform, Guid ownerId, Vector3? impulse = null, bool notifyPrinterBought = false )
	{
		var modelPath = ResolveModelPath( definition );
		if ( modelPath is null )
		{
			Log.Warning( $"PropFactory: no model for {definition.Id}" );
			return null;
		}

		var entity = scene.CreateObject( true );
		entity.Name = definition.DisplayName;
		entity.WorldTransform = transform;

		var renderer = entity.Components.Create<ModelRenderer>();
		renderer.Model = Model.Load( modelPath );
		renderer.Tint = definition.ModelTint;

		entity.Components.Create<PlaceableProp>();

		if ( definition.Category == PropCategory.Printer )
			entity.Components.Create<MoneyPrinter>();
		else if ( definition.Category == PropCategory.Turret )
		{
			entity.Components.Create<Turret>();
			entity.Components.Create<TurretUpgrade>();
		}

		var startMotion = PropPhysicsSetup.WantsMotionOnSpawn( definition, impulse.HasValue );
		PropGameplayBootstrap.Ensure( entity, definition, autoAttach: true, startMotionEnabled: startMotion );

		entity.NetworkSpawn();

		if ( entity.Components.TryGet<PlaceableProp>( out var prop ) )
			prop.Initialize( definition, ownerId );

		if ( entity.Components.TryGet<MoneyPrinter>( out var printer ) )
			printer.Initialize( definition, ownerId, notifyPrinterBought );

		if ( entity.Components.TryGet<Turret>( out var turret ) )
			turret.Initialize( definition, ownerId );

		if ( impulse.HasValue && entity.Components.TryGet<Rigidbody>( out var rb ) )
		{
			rb.MotionEnabled = true;
			rb.Velocity = impulse.Value;
		}

		Log.Info( $"PropFactory: spawned {definition.Id} using {modelPath}" );
		return entity;
	}
}
