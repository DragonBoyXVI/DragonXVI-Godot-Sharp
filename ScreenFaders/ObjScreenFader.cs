using DragonXVI.XVIGodot.PropertyStripping;
using Godot;
using Godot.Collections;

namespace DragonXVI.XVIGodot.ScreenFaders;

/// <summary>
/// An abstract base of what a fader is excpected to have.
/// Extend this class to make your own.
/// I recommend just using the default implementation.
/// </summary>
[GlobalClass, Tool]
public abstract partial class ObjScreenFader : Control
{
	public ObjScreenFader()
	{
		MouseFilter = MouseFilterEnum.Ignore;
	}
	
	[Signal]
	public delegate void AnimationFinishedEventHandler( bool screenHidden );

	public override void _Ready()
	{
		if ( Engine.IsEditorHint() ) XVIFuncs.SetNodeProcesses( this, false );
	}
	public override bool _PropertyCanRevert(StringName property)
	{
		if ( property == Control.PropertyName.MouseFilter) return true;
		return base._PropertyCanRevert(property);
	}
	public override Variant _PropertyGetRevert(StringName property)
	{
		if ( property == Control.PropertyName.MouseFilter ) return (long)MouseFilterEnum.Ignore;
		return base._PropertyGetRevert(property);
	}
    /// <summary>
    /// Called when this should play the screen hiding animation.
    /// </summary>
    public abstract void HideScreen();
    /// <summary>
    /// Called when this should play the screen revealing animation.
    /// </summary>
	public abstract void ShowScreen();
	
    /// <summary>
    /// Call this in an animation to notify the manager that the animation has finished.
	/// Can be called anywhere in the animation youd like.
    /// </summary>
    /// <param name="screenHidden">True if the screen is hidden, and false if visible.</param>
    public void EmitAnimationFinished( bool screenHidden ) => EmitSignalAnimationFinished( screenHidden );

}