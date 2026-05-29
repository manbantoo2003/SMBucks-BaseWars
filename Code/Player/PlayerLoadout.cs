namespace Sandbox;

/// <summary>
/// Owned and equipped weapons for the local player.
/// </summary>
public sealed class PlayerLoadout : Component
{
	[Sync] public string OwnedWeaponsCsv { get; set; } = "crowbar";
	[Sync] public string ActiveRaidToolId { get; set; } = "crowbar";
	[Sync] public string ActiveGunId { get; set; } = "";

	HashSet<string> _owned = new();

	protected override void OnStart()
	{
		ParseOwned();
		if ( Network.IsOwner && _owned.Count == 0 )
			_owned.Add( "crowbar" );
	}

	public bool OwnsWeapon( string weaponId )
	{
		ParseOwned();
		return _owned.Contains( weaponId );
	}

	[Rpc.Host]
	public void RequestEquip( string weaponId )
	{
		if ( !WeaponRegistry.TryGet( weaponId, out var definition ) )
			return;

		if ( !OwnsWeapon( weaponId ) )
			return;

		if ( !string.IsNullOrEmpty( definition.RequiredResearchId )
			&& !PlayerResearch.HasCompleted( Components.Get<PlayerStats>(), definition.RequiredResearchId ) )
			return;

		if ( definition.Category == WeaponCategory.RaidTool )
			ActiveRaidToolId = weaponId;
		else if ( definition.Category == WeaponCategory.Gun )
			ActiveGunId = weaponId;
	}

	[Rpc.Host]
	public void RequestBuyWeapon( string weaponId )
	{
		if ( !WeaponRegistry.TryGet( weaponId, out var definition ) )
			return;

		if ( OwnsWeapon( weaponId ) )
			return;

		if ( !Components.TryGet<PlayerStats>( out var stats ) )
			return;

		if ( !string.IsNullOrEmpty( definition.RequiredResearchId )
			&& !PlayerResearch.HasCompleted( stats, definition.RequiredResearchId ) )
			return;

		if ( definition.Cost > 0 && !GameManager.Instance.TrySpend( stats, definition.Cost ) )
			return;

		ParseOwned();
		_owned.Add( weaponId );
		OwnedWeaponsCsv = string.Join( ",", _owned );
	}

	void ParseOwned()
	{
		_owned.Clear();
		if ( string.IsNullOrWhiteSpace( OwnedWeaponsCsv ) )
			return;

		foreach ( var part in OwnedWeaponsCsv.Split( ',', StringSplitOptions.RemoveEmptyEntries ) )
			_owned.Add( part.Trim() );
	}
}
