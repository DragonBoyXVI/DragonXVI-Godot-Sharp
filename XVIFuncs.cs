using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Godot;
using Godot.Collections;

namespace DragonXVI.XVIGodot;

/// <summary>
/// Utility class that holds helpful godot specific functions.
/// </summary>
[GlobalClass, Tool]
public abstract partial class XVIFuncs : GodotObject
{
    /// <summary>
    /// Sets all node processes that have a "SetProcess" method.
    /// Please note that setting all of these to true on a node that doesnt use all these functions is a waste, as the engine will call empty methods it would have skipped otherwise.
    /// 
    /// By default this sets all processes to false, especially useful for tool nodes.
    /// </summary>
    /// <param name="node">The node to set processes on.</param>
    /// <param name="enabled">True for enabled, false for disabled. Is false by default.</param>
    public static void SetNodeProcesses( Node node, bool enabled = false )
    {
        node.SetProcess(enabled);
        node.SetPhysicsProcess(enabled);
        node.SetProcessInput(enabled);
        node.SetProcessShortcutInput(enabled);
        node.SetProcessUnhandledInput(enabled);
        node.SetProcessUnhandledKeyInput(enabled);
    }

    /// <summary>
    /// Reads the contents of a file and returns it as a variant.
	/// Can return null.
    /// </summary>
    /// <param name="filePath">Godot friendly path to the file.</param>
    /// <returns></returns>
    public static Variant ReadFileAsVariant( string filePath )
	{
		Debug.Assert( FileAccess.FileExists( filePath ), $"Bad file path or file doesnt exist: {filePath}" );
		FileAccess? file = FileAccess.Open( filePath, FileAccess.ModeFlags.Read );
		Debug.Assert( file is not null, $"File at {filePath} cannot be opened. {FileAccess.GetOpenError()}" );
		var fileString = file.GetAsText();
		file.Close();
		file.Dispose();
		
		return Json.ParseString( fileString );
	}
	
    /// <summary>
    /// If the name of the property is in the provided list, its usage flags are set to none.
	/// If you dont understand, look at how stripped nodes use it.
    /// </summary>
    /// <param name="property"></param>
    /// <param name="list"></param>
    public static void DisablePropertyByList( Dictionary property, IEnumerable<string> list )
	{
		if ( list.Contains( (string)property[ Property.Name ] ) )
		{
			property[ Property.Usage ] = (long)PropertyUsageFlags.None;
		}
	}
	/// <summary>
	/// GDscript safe version.
	/// </summary>
	public static void DisablePropertyByListGD( Dictionary property, string[] list )
	{
		DisablePropertyByList( property, list );
	}

    /// <summary>
    /// Turns a resource into a json string, ready to be stored as you wish.
	/// Only stores exported variables.
    /// </summary>
    /// <param name="resource">The resource to get variables from.</param>
    /// <param name="includeMetadata">If true, metadata properties are included. This includes script uids.</param>
    /// <param name="useDefaultBlacklist">If true, a default blacklist is used. Includesn the script, and resource_* properties.</param>
    /// <param name="extendedBlacklist">An extended blacklist. Just put the name of the property you wish to ignore in here.</param>
    /// <returns></returns>
    public static string ExtractJsonFromReource( Resource resource, bool includeMetadata = false, bool useDefaultBlacklist = true, string[]? extendedBlacklist = null )
	{
		Dictionary jsonDict = [];
		
		return Json.Stringify( jsonDict );
	}
}