namespace Sandbox;

/// <summary>
/// Handles raid tools and guns for the owning player.
/// </summary>
public sealed class HeldWeapon : Component
{
	TimeSince _timeSinceRaid;
	TimeSince _timeSinceGun;

	protected override void OnUpdate()
	{
		if ( !Network.IsOwner || GameMenu.IsOpen )
			return;

		if ( Components.TryGet<PlayerToolSelector>( out var tools ) && !PlayerToolSelector.IsHands( tools.ActiveTool ) )
			return;

		if ( !Components.TryGet<PlayerLoadout>( out var loadout ) )
			return;

		if ( Input.Pressed( "Attack1" ) )
			TryFireWeapon( loadout.ActiveRaidToolId, ref _timeSinceRaid );

		if ( Input.Down( "Attack2" ) )
			TryFireWeapon( loadout.ActiveGunId, ref _timeSinceGun );
	}

	void TryFireWeapon( string weaponId, ref TimeSince cooldown )
	{
		if ( string.IsNullOrEmpty( weaponId ) )
			return;

		if ( !WeaponRegistry.TryGet( weaponId, out var definition ) )
			return;

		if ( cooldown < definition.FireInterval )
			return;

		cooldown = 0;

		if ( !PlayerToolTrace.TryGetAimRay( this, out var aimRay ) )
			return;

		SceneTraceResult trace = SceneTraceUtil.TraceRay(
			GameObject.Scene,
			aimRay,
			definition.Range,
			GameObject );

		if ( !trace.Hit )
			return;

		var damageType = definition.Category == WeaponCategory.RaidTool
			? DamageType.Raid
			: DamageType.Bullet;

		var info = new CombatDamageInfo
		{
			Amount = damageType == DamageType.Raid ? definition.RaidDamage : definition.PlayerDamage,
			Type = damageType,
			AttackerId = Network.OwnerId
		};

		if ( info.Amount <= 0f )
			return;

		var hitObject = SceneTraceUtil.GetGameObject( trace );
		if ( hitObject is null )
			return;

		var prop = hitObject.Components.Get<PlaceableProp>( FindMode.InAncestors );
		if ( prop is not null )
		{
			prop.TakeDamage( info );
			return;
		}

		var targetStats = hitObject.Components.Get<PlayerStats>( FindMode.InAncestors );
		var selfStats = Components.Get<PlayerStats>();
		if ( targetStats is null || targetStats == selfStats )
			return;

		if ( damageType == DamageType.Bullet )
		{
			if ( GangManager.Instance is not null
				&& GangManager.Instance.AreAllies( Network.OwnerId, targetStats.Network.OwnerId ) )
				return;

			targetStats.TakeDamage( info );
		}
	}
}
