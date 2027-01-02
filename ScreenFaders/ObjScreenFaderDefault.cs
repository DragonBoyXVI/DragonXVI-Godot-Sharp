using System.Collections.Generic;
using System.Diagnostics;
using Godot;

namespace DragonXVI.XVIGodot.ScreenFaders;

[GlobalClass, Tool]
public partial class ObjScreenFaderDefault : ObjScreenFader
{
	private static readonly StringName AnimNameHide = "hide_screen";
	private static readonly StringName AnimNameShow = "show_screen";
	
	[Export]
	private AnimationPlayer? animationPlayer;

	public override void _Ready()
	{
		base._Ready();
		if ( Engine.IsEditorHint() )
		{
			if ( animationPlayer is null )
			{
				animationPlayer = new();
				AddChild( animationPlayer, true );
				animationPlayer.Owner = this;
			}
		}
	}
	public override void _Notification(int what)
	{
		if ( what == NotificationEditorPostSave ) UpdateConfigurationWarnings();
	}
	public override string[] _GetConfigurationWarnings()
	{
		List<string> warnings = [];
		
		if ( animationPlayer is null )
		{
			warnings.Add( "Animation player is missing!! Please add one or close and reopen this scene to generate one." );
		}
		else
		{
			const string warningString = "Animation player doesnt have a {0} animation! Please add one and save the scene.";
			if ( !animationPlayer.HasAnimation( AnimNameHide ) ) warnings.Add( string.Format( warningString, AnimNameHide ) );
			if ( !animationPlayer.HasAnimation( AnimNameShow ) ) warnings.Add( string.Format( warningString, AnimNameShow ) );
		}
		
		return [.. warnings];
	}

    public override void HideScreen()
    {
		Debug.Assert( animationPlayer is not null );
        animationPlayer.Play(AnimNameHide);
    }

    public override void ShowScreen()
    {
		Debug.Assert( animationPlayer is not null );
        animationPlayer.Play(AnimNameShow);
    }
}