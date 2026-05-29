namespace Sandbox;

public static class PropToolRules
{
	public static bool TryGetPlaceableFromTrace( SceneTraceResult trace, out PlaceableProp placeable )
	{
		placeable = null;
		var hitObject = SceneTraceUtil.GetGameObject( trace );
		if ( hitObject is null )
			return false;

		placeable = hitObject.Components.Get<PlaceableProp>( FindMode.InAncestors );
		return placeable is not null;
	}

	public static bool CanUseToolsOn( PlaceableProp placeable, Connection caller )
	{
		if ( placeable is null || caller is null )
			return false;

		if ( placeable.OwnerId != caller.Id )
		{
			GameMenu.NotifyToast( "You can only use tools on your own props" );
			return false;
		}

		return true;
	}

	public static bool CanGrab( PlaceableProp placeable, Connection caller )
	{
		if ( !CanUseToolsOn( placeable, caller ) )
			return false;

		if ( placeable.IsFrozen )
		{
			GameMenu.NotifyToast( "Prop is frozen" );
			return false;
		}

		return true;
	}
}
