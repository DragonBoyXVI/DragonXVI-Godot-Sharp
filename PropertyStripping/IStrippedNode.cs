using Godot;

namespace DragonXVI.XVIGodot.PropertyStripping;


/// <summary>
/// Simple interface that mostly just reminds you to disable properties.
/// </summary>
public interface IStrippedNode
{
    protected abstract static string[] GetDisabledPropertyNames();
}

