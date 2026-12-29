using System.Collections.Generic;
using Godot;

namespace DragonXVI.XVIGodot;

[GlobalClass, Tool]
public abstract partial class CmdlineParser : GodotObject
{
    /// <summary>
    /// Usable for developer features.
    /// </summary>
	public const string DevMode = "--dev";
    /// <summary>
    /// Provided by the godot editor.
	/// You can also use the feature tag system for this.
    /// </summary>
	public const string Editor = "--editor";
    /// <summary>
    /// Godot fps argument.
	/// If your game never modifies the fps itself, then you dont need to touch this.
	/// Otherwise you may wish to handle this yourself.
    /// </summary>
	public const string Fps = "--max-fps";

    /// <summary>
    /// Where cmd args are stored.
    /// </summary>
    private static readonly Dictionary<string, string> CommandLineArgs = [];
	static CmdlineParser() 
	{
		GD.Print( "CMD Line parser running." );
		var arguments = OS.GetCmdlineArgs();
		for (int i = 0; i < arguments.Length; i++)
		{
			var argString = arguments[ i ];
			
			if ( !argString.StartsWith( "--" ) ) continue;
			if ( i < arguments.Length - 1 )
			{
				string nextString = arguments[ i + 1 ];
				if ( !nextString.StartsWith( "--" ) )
				{
					CommandLineArgs[ argString ] = nextString;
					continue;
				}
			}
			
			if ( argString.Contains( '=' ) )
			{
				var values = argString.Split( '=' );
				CommandLineArgs[ values[ 0 ] ] = values[ 1 ];
				continue;
			}
			
			CommandLineArgs[ argString ] = "";
		}
}

    /// <summary>
    /// Returns true if the command line has that argument. Ignores its value.
    /// </summary>
    /// <param name="arg">The argument to check for.</param>
    /// <returns>True if the command line has that argument.</returns>
    public static bool HasArg( string arg ) => CommandLineArgs.ContainsKey( arg );
    /// <summary>
    /// Returns a string that represents the value given to that argument.
    /// </summary>
    /// <param name="arg">The argument to check.</param>
    /// <param name="fallback">The fallback to return if there is no argument.</param>
    /// <returns>A string value, or the fallback if the arguemnt is absent.</returns>
    public static string GetArgValue( string arg, string fallback = "" )
	{
		if ( CommandLineArgs.TryGetValue( arg, out var val ) ) return val;
		return fallback;
	}
}