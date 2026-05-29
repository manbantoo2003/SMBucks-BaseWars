namespace Sandbox;

/// <summary>
/// Phase 7 stub: team/gang membership and shared base rules.
/// </summary>
public sealed class GangManager : Component
{
	public static GangManager Instance { get; private set; }

	[Property] public bool FriendlyFire { get; set; } = false;

	protected override void OnAwake()
	{
		Instance = this;
	}

	protected override void OnDestroy()
	{
		if ( Instance == this )
			Instance = null;
	}

	public bool AreAllies( Guid playerA, Guid playerB )
	{
		if ( playerA == playerB )
			return true;

		// TODO: compare gang ids when gangs are implemented
		return false;
	}
}
