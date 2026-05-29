namespace Sandbox;

/// <summary>
/// Per-player synced economy and combat state.
/// </summary>
public sealed class PlayerStats : Component, IDamageable
{
	[Sync] public int Money { get; set; } = 500;
	[Sync] public float Health { get; set; } = 100f;
	[Sync] public float MaxHealth { get; set; } = 100f;
	[Sync] public bool IsDead { get; set; }

	public static PlayerStats Local =>
		Game.ActiveScene?.GetAllComponents<PlayerStats>()
			.FirstOrDefault( x => x.Network.IsOwner );

	[Rpc.Host]
	public void RequestBuy( string propId )
	{
		GameManager.Instance?.BuyAndSpawn( propId, Network.OwnerId );
	}

	[Rpc.Host]
	public void TakeDamage( CombatDamageInfo info )
	{
		if ( IsDead || info.Amount <= 0f )
			return;

		if ( info.Type != DamageType.Bullet && info.Type != DamageType.Explosive )
			return;

		Health -= info.Amount;

		if ( Health <= 0f )
			Die( info.AttackerId );
	}

	void Die( Guid killerId )
	{
		IsDead = true;
		Health = 0f;
		GameManager.Instance?.OnPlayerKilled( this, killerId );
		_ = RespawnAfterDelay();
	}

	async Task RespawnAfterDelay()
	{
		await Task.DelayRealtimeSeconds( 3f );

		if ( !GameObject.IsValid() )
			return;

		var spawn = Scene.GetAllComponents<SpawnPoint>().FirstOrDefault();
		if ( spawn is not null )
			GameObject.WorldPosition = spawn.WorldPosition;

		Health = MaxHealth;
		IsDead = false;
	}

	protected override void OnDestroy()
	{
		if ( GameManager.Instance is not null && Network.OwnerId != Guid.Empty )
		{
			var connection = Connection.Find( Network.OwnerId );
			if ( connection is not null )
				GameManager.Instance.UnregisterPlayer( connection );
		}
	}
}
