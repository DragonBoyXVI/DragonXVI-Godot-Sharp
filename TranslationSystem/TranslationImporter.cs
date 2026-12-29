using System.Collections.Generic;
using System.Diagnostics;
using Godot;

namespace DragonXVI.XVIGodot.TranslationSystem;

/// <summary>
/// This class is designed to work around the (in my opinion) clunky Godot translation system.
/// Simply provide this class with a json file, or a directory of files to parse, and it will fill out everything just like godot would.
/// 
/// This class also allows non string data to be stored, like arrays of messages or numbers.
/// This allows you to have different random messages or paramaters per language, how you use it is up to you!
/// 
/// The main difference for this new class compaired to the old one is that the functions just return data, and dont store it
/// unless you do so yourself.
/// Fuctions that do not do that say so in their tooltip.
/// </summary>
[GlobalClass, Tool]
public abstract partial class TranslationImporter : GodotObject
{
    /// <summary>
    /// Key reserved for checking locales in dictionaries.
    /// </summary>
    private const string LocaleKey = "locale";
	
	/// <summary>
	/// Keeps extra data loaded from translation locales.
	/// </summary>
	private static readonly Dictionary< string, Dictionary< string, Variant > > ExtraData = [];
	
	/// <summary>
	/// Returns a value form the extra data cache.
	/// Can return null.
	/// </summary>
	/// <param name="dataKey">String key for the data you want.</param>
	/// <param name="locale">Optonal locale. By default it uses the current one from the <see cref="TranslationServer"/>.</param>
	/// <returns></returns>
	public static Variant GetExtraData( string dataKey, string? locale = null )
	{
		if ( string.IsNullOrWhiteSpace( locale ) ) locale = TranslationServer.GetLocale();
		Debug.Assert( ExtraData.ContainsKey( locale ) );
		var dataDict = ExtraData[ locale ];
		Debug.Assert( dataDict.ContainsKey( dataKey ) );
		return dataDict[ dataKey ];
	}
    /// <summary>
    /// Store data into the extra data storage.
	/// If that data already exists, this overwrites it.
    /// </summary>
    /// <param name="data">The data to store.</param>
    /// <param name="dataKey">String key to store the data under.</param>
    /// <param name="locale">Optional locale. If none is given it grabs the current locale from <see cref="TranslationServer"/></param>
    public static void StoreExtraData( Variant data, string dataKey, string? locale = null )
	{
		if ( string.IsNullOrWhiteSpace( locale ) ) locale = TranslationServer.GetLocale();
		Debug.Assert( ExtraData.ContainsKey( locale ) );
		ExtraData[ locale ][ dataKey ] = data;
	}

    /// <summary>
	/// GDSCRIPT VER
    /// This takes a Godot Dictionary and returns a Translation object with the strings added to it as messages.
	/// All keys in the dict will be cast to strings, and any values that arent strings will be stored in the extra dict.
	/// 
	/// Please note that, even though the extra dict inst marked as an out, its meant to be used as one. Its simply omitted for use in GDScript.
	/// This does infact work. Even in GDScript.
    /// </summary>
    /// <param name="dict">The dict to parse.</param>
    /// <param name="extraDataDict">The dict to store extra data in.</param>
    /// <returns>Filled out translation object.</returns>
    public static Translation? ParseDictToTranslation( Godot.Collections.Dictionary dict, Godot.Collections.Dictionary? extraDataDict = null )
	{
		extraDataDict ??= [];
		
		Debug.Assert( dict.ContainsKey( LocaleKey ), $"This dict does not describe what locale it belongs to. Please do so in the {LocaleKey} key." );
		string locale = (string)dict[ LocaleKey ];
		Translation translation = new()
		{
			Locale = locale
		};
		
		foreach ( var entry in dict )
		{
			var key = (string)entry.Key;
			if ( key == LocaleKey ) continue;
			if ( entry.Value.VariantType == Variant.Type.String )
			{
				translation.AddMessage( key, entry.Value.ToString() );
			}
			else
			{
				extraDataDict[ key ] = entry.Value;
			}
		}
		
		return translation;
	}
    /// <summary>
    /// Shoddy asf generic but yk what it works.
    /// </summary>
    /// <param name="dict">The key/value structure to parse.</param>
    /// <param name="extraDataDict">The key/value structure to store extra data in.</param>
    /// <returns>Filled out translation object.</returns>
    public static Translation? ParseDictToTranslation( IDictionary<Variant, Variant> dict, IDictionary<string, Variant>? extraDataDict = null )
	{
		Godot.Collections.Dictionary mainDict = [];
		foreach ( var entry in dict )
		{
			mainDict[ entry.Key ] = entry.Value;
		}
		Godot.Collections.Dictionary gdict = [];
		var trans = ParseDictToTranslation( mainDict, gdict );
		
		if ( extraDataDict is null ) return trans;
		
		foreach ( var entry in gdict )
		{
			extraDataDict[ (string)entry.Key ] = entry.Value;
		}
		
		return trans;
	}

    /// <summary>
    /// Money maker function.
	/// Parses the provided dir for files, and if it finds any it will try to import them as translations.
	/// 
	/// This is a generalized all purpose function. If you wish to change its behaviour feel free ro write your own.
    /// </summary>
    /// <param name="dirPath">File path to the dir. Can be a godot file path.</param>
    /// <param name="searchSubdirs">If true, all folders in the dir will be recursively searched.</param>
    public static void HarvestDirForTranslations( string dirPath, bool searchSubdirs = true )
	{
		GD.Print( "start" );
		//Debug.Assert( DirAccess.DirExistsAbsolute( dirPath ), $"Provided directory does not exist! {dirPath}" );
		DirAccess dir = DirAccess.Open( dirPath );
		//Debug.Assert( dir is not null, $"Directory open failed! Path: {dirPath}, Reason: {DirAccess.GetOpenError()}" );
		
		_ = dir.ListDirBegin();
		string fileName = dir.GetNext();
		while ( fileName != "")
		{
			GD.Print(dir.GetCurrentDir() + "/" + fileName);
			if ( dir.CurrentIsDir() && searchSubdirs )
			{
				HarvestDirForTranslations( dir.GetCurrentDir() + "/" + fileName );
			}
			else
			{
				var dict = (Godot.Collections.Dictionary)GD.Convert( XVIFuncs.ReadFileAsVariant( dir.GetCurrentDir() + "/" + fileName ), Variant.Type.Dictionary );
				if ( dict is not null && dict.Count > 0 && dict.ContainsKey( LocaleKey ) )
				{
					string locale = (string)dict[ LocaleKey ];
					Dictionary< string, Variant> extraDataDict = [];
					var translation = ParseDictToTranslation( dict, extraDataDict );
					
					ExtraData[ locale ] = extraDataDict;
					TranslationServer.AddTranslation( translation );
				}
			}
			
			fileName = dir.GetNext();
		}
		dir.ListDirEnd();
	}
}