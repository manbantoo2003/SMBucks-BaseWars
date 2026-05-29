namespace Sandbox;

/// <summary>
/// Per-player research progress. Gates tier unlocks in spawn menu and purchases.
/// </summary>
public sealed class PlayerResearch : Component
{
	[Sync] public string CompletedResearchCsv { get; set; } = "";
	[Sync] public string ActiveResearchId { get; set; } = "";
	[Sync] public float ResearchEndTime { get; set; }

	HashSet<string> _completed = new();

	protected override void OnStart()
	{
		ParseCompleted();
	}

	protected override void OnFixedUpdate()
	{
		if ( IsProxy )
			return;

		if ( string.IsNullOrEmpty( ActiveResearchId ) )
			return;

		if ( Time.Now < ResearchEndTime )
			return;

		CompleteResearch( ActiveResearchId );
		ActiveResearchId = "";
		ResearchEndTime = 0;
	}

	public bool HasCompleted( string researchId )
	{
		if ( string.IsNullOrEmpty( researchId ) )
			return true;

		ParseCompleted();
		return _completed.Contains( researchId );
	}

	public static bool HasCompleted( PlayerStats stats, string researchId )
	{
		if ( stats is null || string.IsNullOrEmpty( researchId ) )
			return string.IsNullOrEmpty( researchId );

		if ( !stats.Components.TryGet<PlayerResearch>( out var research ) )
			return false;

		return research.HasCompleted( researchId );
	}

	[Rpc.Host]
	public void RequestStartResearch( string researchId )
	{
		if ( !ResearchRegistry.TryGet( researchId, out var definition ) )
			return;

		if ( HasCompleted( researchId ) )
			return;

		if ( !string.IsNullOrEmpty( ActiveResearchId ) )
			return;

		foreach ( var prereq in definition.PrerequisiteIds )
		{
			if ( !HasCompleted( prereq ) )
				return;
		}

		if ( !Components.TryGet<PlayerStats>( out var stats ) )
			return;

		if ( !GameManager.Instance.TrySpend( stats, definition.Cost ) )
			return;

		ActiveResearchId = researchId;
		ResearchEndTime = Time.Now + definition.DurationSeconds;
	}

	void CompleteResearch( string researchId )
	{
		ParseCompleted();
		_completed.Add( researchId );
		CompletedResearchCsv = string.Join( ",", _completed );
		GameMenu.NotifyToast( $"Research complete: {researchId}" );
	}

	void ParseCompleted()
	{
		_completed.Clear();
		if ( string.IsNullOrWhiteSpace( CompletedResearchCsv ) )
			return;

		foreach ( var part in CompletedResearchCsv.Split( ',', StringSplitOptions.RemoveEmptyEntries ) )
			_completed.Add( part.Trim() );
	}
}
