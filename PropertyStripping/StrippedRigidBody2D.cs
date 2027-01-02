using Godot;
using Godot.Collections;

namespace DragonXVI.XVIGodot.PropertyStripping;


/// <summary>
/// A rigid body with some properties disabled, so they can be enabled in code instead.
/// 
/// Note that all disabled properties are set to 0.
/// </summary>
[Tool, GlobalClass]
public partial class StrippedRigidBody2d : RigidBody2D, IStrippedNode
{
    public static string[] GetDisabledPropertyNames()
    {
        return [
			CollisionObject2D.PropertyName.CollisionLayer,
			CollisionObject2D.PropertyName.CollisionMask,
			CollisionObject2D.PropertyName.CollisionPriority,
			CollisionObject2D.PropertyName.InputPickable,
            CanvasItem.PropertyName.ZIndex,
        ];
    }
    
    public StrippedRigidBody2d()
    {
        CollisionLayer = 0;
        CollisionMask = 0;
        InputPickable = false;
    }

	public override void _ValidateProperty(Dictionary property) => XVIFuncs.DisablePropertyByList(property, GetDisabledPropertyNames());
	public override void _Ready()
    {
        if (Engine.IsEditorHint())
        {
            XVIFuncs.SetNodeProcesses(this, false);
            return;
        }
    }
}