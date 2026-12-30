using Godot;

namespace DragonXVI.XVIGodot.WokeLiberalMindVirus;

/// <summary>
/// Resource for pronouns.
/// You should provide them in lowercase, and capitalize them as needed.
/// </summary>
[GlobalClass, Tool]
public partial class Pronouns : Resource
{
    /// <summary>
    /// Name of the pronoun set.
	/// Eg, He/Him/His.
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "He/Him/His...")]
    public string PronounName = "";
	
    /// <summary>
    /// Refers to the subject directly.
	/// "He went to the store."
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "There he is...")]
    public string Nominative = "";
    /// <summary>
    /// The subject did an action.
	/// "I met him today."
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "Thats him there...")]
    public string Accusaive = "";
    /// <summary>
    /// Possesses an object.
	/// "He walked his dog today."
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "This book is his...")]
    public string PronominalPossessive = "";
    /// <summary>
    /// Possesses a previously mentioned object.
	/// "If i need a book my friend will let me borrow his."
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "This is his book...")]
    public string PredicativePossessive = "";
    /// <summary>
    /// The subject refrences itself.
	/// "He drove himself to school."
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "Himself...")]
    public string ReflexivePronoun = "";
    /// <summary>
    /// Polite pronoun, not every set has one. Leave blank in that case.
	/// "Excuse me Ma'am".
    /// </summary>
	[Export(PropertyHint.PlaceholderText, "Ma'am...")]
    public string Voacative = "";
}