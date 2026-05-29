namespace Sandbox;

/// <summary>
/// Keeps the citizen body mesh loaded and visible on the player prefab.
/// </summary>
public sealed class PlayerCitizenBody : Component
{
	const string CitizenModelPath = "models/citizen/citizen.vmdl";

	protected override void OnStart()
	{
		EnsureCitizenBody();
	}

	protected override void OnEnabled()
	{
		EnsureCitizenBody();
	}

	public void EnsureCitizenBody()
	{
		GameObject bodyGo = null;
		SkinnedModelRenderer renderer = null;

		foreach ( var child in GameObject.Children )
		{
			if ( child.Name != "Body" )
				continue;

			bodyGo = child;
			renderer = child.Components.Get<SkinnedModelRenderer>();
			break;
		}

		if ( bodyGo is null )
		{
			renderer = Components.Get<SkinnedModelRenderer>( FindMode.InDescendants );
			bodyGo = renderer?.GameObject;
		}

		if ( bodyGo is not null )
			bodyGo.Enabled = true;

		if ( renderer is null )
		{
			Log.Warning( "PlayerCitizenBody: no SkinnedModelRenderer on Body child." );
			return;
		}

		renderer.Enabled = true;

		var model = Model.Load( CitizenModelPath );
		if ( model is not null && model.IsValid )
			renderer.Model = model;
	}

	public void SetBodyVisible( bool visible )
	{
		foreach ( var child in GameObject.Children )
		{
			if ( child.Name != "Body" )
				continue;

			child.Enabled = visible;
			if ( child.Components.TryGet<SkinnedModelRenderer>( out var renderer ) )
				renderer.Enabled = visible;
		}
	}
}
