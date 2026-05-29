namespace Sandbox;

/// <summary>
/// Ensures a map exists at runtime. Spawns maps/map.prefab when the scene has no MapInstance.
/// </summary>
public sealed class MapBootstrap : Component
{
	[Property] public PrefabFile MapPrefab { get; set; }
	[Property] public string FallbackMapName { get; set; } = "thieves.rpdowntown3t";

	protected override void OnAwake()
	{
		MapPrefab ??= ResourceLibrary.Get<PrefabFile>( "maps/map.prefab" );

		if ( !Game.IsPlaying )
			return;

		if ( Scene.GetAllComponents<MapInstance>().Any() )
			return;

		if ( MapPrefab is not null )
		{
			var prefabScene = SceneUtility.GetPrefabScene( MapPrefab );
			if ( prefabScene is not null )
			{
				prefabScene.Clone();
				Log.Info( "MapBootstrap: loaded maps/map.prefab" );
				return;
			}
		}

		var mapObject = new GameObject( true, "Map" );
		mapObject.SetParent( GameObject );
		var mapInstance = mapObject.Components.Create<MapInstance>();
		mapInstance.MapName = FallbackMapName;
		Log.Info( $"MapBootstrap: created MapInstance ({FallbackMapName})" );
	}
}
