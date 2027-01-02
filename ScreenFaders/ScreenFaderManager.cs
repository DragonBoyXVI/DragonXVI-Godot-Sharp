using System.Diagnostics;
using DragonXVI.XVIGodot.PropertyStripping;
using Godot;
using Godot.Collections;

namespace DragonXVI.XVIGodot.ScreenFaders;

/// <summary>
/// Keeps a screen fader below it.
/// This allows you to easily control its animation, respond to it, and swap out the fader effortlessly.
/// </summary>
[GlobalClass, Tool]
public partial class ScreenFaderManager : Control, IStrippedNode
{
	public static string[] GetDisabledPropertyNames() => [
		Control.PropertyName.MouseFilter,
	];
	
	public ScreenFaderManager()
	{
		MouseFilter = MouseFilterEnum.Ignore;
	}
	
	[Signal]
	public delegate void FaderAnimationFinishedEventHandler( bool screenHidden );
	
	private ObjScreenFader? CurrentFader;
	
	public override void _ValidateProperty(Dictionary property) => XVIFuncs.DisablePropertyByList( property, GetDisabledPropertyNames() );
	
    /// <summary>
    /// Sets the current fader to be the provided one.
	/// Adds it as a child, and frees the previous one it had.
    /// </summary>
    /// <param name="newFader">The new fader to add.</param>
    public void SetFader( ObjScreenFader newFader )
	{
		CurrentFader?.AnimationFinished -= EmitSignalFaderAnimationFinished;
		CurrentFader?.QueueFree();
		CurrentFader = newFader;
		CurrentFader.AnimationFinished += EmitSignalFaderAnimationFinished;
		AddChild( CurrentFader );
	}
    /// <summary>
    /// Same as SetFader, but this one takes a packed scene and makes an instance from it.
	/// Throws an error if the created node isnt an ObjScreenFader.
    /// </summary>
    /// <param name="newFaderScene">The packed scene to make a fader from.</param>
    public void SetFaderScene( PackedScene newFaderScene )
	{
		Debug.Assert( newFaderScene.CanInstantiate() );
		SetFader( newFaderScene.Instantiate<ObjScreenFader>() );
	}
    /// <summary>
    /// Same as SetFader, but this one takes a file path and loads the file.
    /// </summary>
    /// <param name="newFaderPath">The file path to load a fader from.</param>
    public void SetFaderPath( string newFaderPath )
	{
		const string packedSceneHint = "PackedScene";
		Debug.Assert( ResourceLoader.Exists( newFaderPath, packedSceneHint ) );
		SetFaderScene( GD.Load<PackedScene>( newFaderPath ) );
	}

    /// <summary>
    /// Call this to hide the sxreen.
    /// </summary>
    public void HideScreen()
	{
		Debug.Assert( CurrentFader is not null );
		CurrentFader.HideScreen();
	}
    /// <summary>
    /// Call this to show the sxreen.
    /// </summary>
    public void ShowScreen()
	{
		Debug.Assert( CurrentFader is not null );
		CurrentFader.ShowScreen();
	}
}