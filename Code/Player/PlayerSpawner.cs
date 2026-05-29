namespace Sandbox;

/// <summary>
/// Creates a lobby and spawns the player prefab for each connected client.
/// </summary>
public sealed class PlayerSpawner : Component, Component.INetworkListener
{
	[Property] public bool StartServer { get; set; } = true;
	[Property] public PrefabFile PlayerPrefab { get; set; }

	protected override void OnAwake()
	{
		PlayerPrefab ??= ResourceLibrary.Get<PrefabFile>( "prefabs/player.prefab" );
	}

	protected override async Task OnLoad()
	{
		// Scene.IsEditor stays true in the editor — use Game.IsPlaying instead.
		if ( !Game.IsPlaying )
			return;

		if ( StartServer && !Networking.IsActive )
		{
			LoadingScreen.Title = "Creating Lobby";
			await Task.DelayRealtimeSeconds( 0.1f );
			Networking.CreateLobby( new() );
			LoadingScreen.IsVisible = false;
		}
	}

	protected override void OnStart()
	{
		if ( !Game.IsPlaying )
			return;

		_ = EnsureLocalPlayerSpawned();
	}

	async Task EnsureLocalPlayerSpawned()
	{
		// Wait for map to appear and finish loading before spawning.
		for ( var i = 0; i < 150; i++ )
		{
			var map = Scene.GetAllComponents<MapInstance>().FirstOrDefault();
			if ( map is not null && map.IsLoaded )
				break;

			await Task.DelayRealtimeSeconds( 0.1f );
		}

		// OnActive can be slow or skipped in editor play — fallback after a short wait.
		for ( var i = 0; i < 40; i++ )
		{
			if ( HasPlayer( Connection.Local ) )
			{
				HideLoadingScreen();
				return;
			}

			if ( Connection.Local is not null )
			{
				SpawnPlayer( Connection.Local );
				HideLoadingScreen();
				return;
			}

			await Task.DelayRealtimeSeconds( 0.1f );
		}

		Log.Warning( "PlayerSpawner: could not spawn player — check prefabs/player.prefab exists." );
		LoadingScreen.IsVisible = false;
	}

	void HideLoadingScreen()
	{
		LoadingScreen.IsVisible = false;
	}

	public void OnConnected( Connection channel ) => TrySpawnPlayer( channel );

	public void OnActive( Connection channel ) => TrySpawnPlayer( channel );

	void TrySpawnPlayer( Connection channel )
	{
		if ( channel is null )
			return;

		if ( HasPlayer( channel ) )
			return;

		SpawnPlayer( channel );
	}

	bool HasPlayer( Connection channel )
	{
		if ( channel is null )
			return Scene.GetAllComponents<PlayerStats>().Any( x => x.Network.IsOwner );

		return Scene.GetAllComponents<PlayerStats>()
			.Any( x => x.Network.OwnerId == channel.Id );
	}

	void SpawnPlayer( Connection channel )
	{
		if ( PlayerPrefab is null )
		{
			Log.Warning( "PlayerSpawner: missing prefabs/player.prefab" );
			return;
		}

		var prefabScene = SceneUtility.GetPrefabScene( PlayerPrefab );
		if ( prefabScene is null )
		{
			Log.Warning( "PlayerSpawner: could not load player prefab scene." );
			return;
		}

		var spawnPoints = Scene.GetAllComponents<SpawnPoint>().ToArray();
		var startLocation = spawnPoints.Length > 0
			? SpawnHelper.GetSpawnTransform( Random.Shared.FromArray( spawnPoints ) )
			: SpawnHelper.GetSpawnTransform( WorldTransform );
		var player = prefabScene.Clone( startLocation, name: $"Player - {channel.DisplayName}" );
		player.NetworkSpawn( channel );

		if ( player.Components.TryGet<PlayerStats>( out var stats ) && GameManager.Instance is not null )
			GameManager.Instance.RegisterPlayer( channel, stats );

		Log.Info( $"Spawned player for {channel.DisplayName} at {startLocation.Position}" );
	}

}
