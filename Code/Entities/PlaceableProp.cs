namespace Sandbox;

/// <summary>
/// Base-building prop with synced tier, health, and owner.
/// </summary>
public sealed class PlaceableProp : Component, IDamageable
{
	[Sync] public string PropId { get; set; }
	[Sync] public int Tier { get; set; } = 1;
	[Sync] public float Health { get; set; } = 100f;
	[Sync] public Guid OwnerId { get; set; }
	[Sync] public bool IsFrozen { get; set; }

	public float MaxHealth { get; private set; } = 100f;

	public bool IsOwnedBy( Guid connectionId ) => OwnerId == connectionId;

	public void ApplyFrozenState( bool frozen )
	{
		IsFrozen = frozen;

		if ( !Components.TryGet<Rigidbody>( out var body ) )
			return;

		body.MotionEnabled = !frozen;
		if ( frozen )
		{
			body.Velocity = Vector3.Zero;
			body.AngularVelocity = Vector3.Zero;
		}
	}
	public float RaidResistance { get; private set; } = 1f;

	public void Initialize( PropDefinition definition, Guid ownerId )
	{
		PropId = definition.Id;
		Tier = definition.Tier;
		MaxHealth = definition.MaxHealth;
		Health = definition.MaxHealth;
		OwnerId = ownerId;
		RaidResistance = definition.RaidResistance;

		if ( Components.TryGet<ModelRenderer>( out var renderer ) )
		{
			if ( !string.IsNullOrEmpty( definition.ModelPath ) )
				renderer.Model = Model.Load( definition.ModelPath );

			renderer.Tint = definition.ModelTint;
		}

		GameObject.WorldScale = Vector3.One * BalanceTable.GetScale( definition.Tier );

		if ( !IsProxy )
		{
			var motion = PropPhysicsSetup.WantsMotionOnSpawn( definition, false ) && !IsFrozen;
			PropPhysicsSetup.Ensure( GameObject, definition, motion );
		}
	}

	[Rpc.Host]
	public void TakeDamage( float amount, Guid attackerId )
	{
		TakeDamage( new CombatDamageInfo
		{
			Amount = amount,
			Type = DamageType.Raid,
			AttackerId = attackerId
		} );
	}

	public void TakeDamage( CombatDamageInfo info )
	{
		if ( info.Amount <= 0f )
			return;

		if ( info.AttackerId == OwnerId )
			return;

		var damage = info.Amount;
		if ( info.Type == DamageType.Raid )
			damage /= Math.Max( RaidResistance, 0.1f );
		else if ( info.Type == DamageType.Bullet )
			damage *= 0.1f;

		Health -= damage;

		if ( Health <= 0f )
			Kill( info.AttackerId );
	}

	void Kill( Guid attackerId )
	{
		if ( Components.TryGet<MoneyPrinter>( out var printer ) )
			printer.NotifyDestroyed();

		GameManager.Instance?.OnPropDestroyed( this, attackerId );
		GameObject.Destroy();
	}
}
