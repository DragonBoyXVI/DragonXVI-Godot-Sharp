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
    /// Sets a nodes Node.ProcessMode to ProcessMode.Inherit or ProcessMode.Disabled.
    /// </summary>
    /// <param name="node">The node in question.</param>
    /// <param name="enabled">If true, set to enabled/inherit. Otherwise disabled.</param>
    /// <param name="isDeffered">If true, the change is deffered. True by default to prevent phsyics fuckups.</param>
    public static void SetNodeEnabled( Node node, bool enabled, bool isDeffered = true )
	{
		var newMode = enabled ? Node.ProcessModeEnum.Inherit : Node.ProcessModeEnum.Disabled;
		if ( isDeffered )
		{
			node.SetDeferred( Node.PropertyName.ProcessMode, Variant.From( newMode ) );
		}
		else
		{
			node.ProcessMode = newMode;
		}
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

	private static readonly string[] defaultBlacklist = [
		"script",
		Resource.PropertyName.ResourceLocalToScene,
		Resource.PropertyName.ResourcePath,
		Resource.PropertyName.ResourceName,
		Resource.PropertyName.ResourceSceneUniqueId
	];
    /// <summary>
    /// Turns a resource into a json string, ready to be stored as you wish.
	/// Only stores exported variables, and ignores any and all object refrences.
    /// </summary>
    /// <param name="resource">The resource to get variables from.</param>
    /// <param name="includeMetadata">If true, metadata properties are included. This includes script uids.</param>
    /// <param name="useDefaultBlacklist">If true, a default blacklist is used. Includesn the script, and resource_* properties.</param>
    /// <param name="extendedBlacklist">An extended blacklist. Just put the name of the property you wish to ignore in here.</param>
    /// <returns>Stringified resource.</returns>
    public static string ExtractJsonFromReource( Resource resource, bool includeMetadata = false, bool useDefaultBlacklist = true, string[]? extendedBlacklist = null )
	{
		Godot.Collections.Dictionary<string, string> jsonDict = [];
		
		var propertyList = resource.GetPropertyList();
		foreach (var property in propertyList)
		{
			string propertyName = (string)property[ Property.Name ];
			
			if ( propertyName.StartsWith( "metadata" ) )
			{
				if ( !includeMetadata ) continue;
			}
			if ( extendedBlacklist is not null && extendedBlacklist.Contains( propertyName ) )
			{
				continue;
			}
			if ( useDefaultBlacklist )
			{
				if ( defaultBlacklist.Contains( propertyName ) ) continue;
			}
			
			Variant propertyValue = resource.Get( propertyName );
			Variant.Type propertyType = propertyValue.VariantType;
			
			if ( propertyType == Variant.Type.Nil ) continue;
			if ( propertyType == Variant.Type.Object ) continue;
			jsonDict[ propertyName ] = GD.VarToStr( propertyValue );
		}
		
		return Json.Stringify( jsonDict );
	}
	
    /// <summary>
    /// Takes a json string and tries to fill out its properteis using it.
	/// This doesnt check if a value exists or not in the resource, however they should be ignored,
	/// unless Godot changes how "set" works.
    /// </summary>
    /// <param name="resource">The resource to fill out.</param>
    /// <param name="jsonString">The string to parse.</param>
    public static void FillResourceFromJson( Resource resource, string jsonString )
	{
		Variant jsonParsedData = Json.ParseString( jsonString );
		Debug.Assert( jsonParsedData.VariantType != Variant.Type.Nil, "Json could not be parsed!" );
		Debug.Assert( jsonParsedData.VariantType == Variant.Type.Dictionary, $"Json is expected to be of type Dictionary, but is actually of type {jsonParsedData.VariantType}" );
		
		Dictionary propertyDicts = (Dictionary)jsonParsedData;
		foreach (var entry in propertyDicts)
		{
			resource.Set( (string)entry.Key, GD.StrToVar( (string)entry.Value ) );
		}
	}
	
	/// <summary>
	/// Returns a funny quote.
	/// </summary>
	public static string GetRandomFunnySplash() => XVIFunny.FunnyQuotes[GD.Randi() % XVIFunny.FunnyQuotes.Length];
}