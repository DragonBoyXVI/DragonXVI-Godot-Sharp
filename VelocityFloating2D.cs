using Godot;

namespace DragonXVI.XVIGodot;

/// <summary>
/// Gives generic velocity control in a top down view.
/// </summary>
[GlobalClass, Tool]
public partial class VelocityFloating2D : Node
{
    /// <summary>
    /// The highest speed this can normally reach.
    /// </summary>
    [ExportGroup("Speed")]
	[Export(PropertyHint.Range, "0.0,2000.0,1.0,or_greater")]
	public float MaxVelocity = 800f;
    /// <summary>
    /// How many pix/sec this speeds up by.
	/// A higher value feels more responsive, and a lower one more slippery.
    /// </summary>
	[Export(PropertyHint.Range, "0.0,5000.0,1.0,or_greater")]
	public float Acceleration = 3000f;
    /// <summary>
    /// How many pix/sec this slows down by.
	/// A higher value feels more responsive, and a lower one more slippery.
    /// </summary>
	[Export(PropertyHint.Range, "0.0,5000.0,1.0,or_greater")]
	public float Deceleration = 4000f;
	
    /// <summary>
    /// How many pix/sec this speeds up by.
	/// A higher value feels more responsive, and a lower one more slippery.
    /// </summary>
	[ExportGroup("Turning")]
	[Export(PropertyHint.Range, "0.0,180.0,1.0,radians_as_degrees")]
	public float TurnDecelLimit = float.Pi;
	
	public Vector2 CurrentVelocity = Vector2.Zero;

    /// <summary>
    /// Makes this accelerate to a target velocity.
	/// This ignores max velocity and deceleration.
    /// </summary>
    /// <param name="delta">Time delta.</param>
    /// <param name="targetVelocity">The target velocity.</param>
    public void AccelerateToVelocity( float delta, Vector2 targetVelocity )
	{
		float velocityDelta = delta * Acceleration;
		CurrentVelocity = CurrentVelocity.MoveToward( targetVelocity, velocityDelta );
	}
    /// <summary>
    /// Makes this decelerate to a full stop.
    /// </summary>
    /// <param name="delta">Time delta.</param>
    public void Decelerate( float delta )
	{
		float velocityDelta = delta * Deceleration;
		CurrentVelocity = CurrentVelocity.MoveToward( Vector2.Zero, velocityDelta );
	}
    /// <summary>
    /// Tells this to simulate moving in a direction. The speed this moves to depends on the length of the direction vector
	/// with a normal being standard max speed.
    /// </summary>
    /// <param name="delta">Time delta.</param>
    /// <param name="direction">Direction to move in. Its length will affect the speed this reaches.</param>
    public void AccelerateInDirection( float delta, Vector2 direction )
	{
		if ( direction.IsZeroApprox() )
		{
			Decelerate( delta );
			return;
		}
		
		float angleDiff = float.Abs( CurrentVelocity.AngleTo( direction ) );
		if ( angleDiff > TurnDecelLimit && !CurrentVelocity.IsZeroApprox() )
		{
			Decelerate( delta );
			return;
		}
		
		var targetVelocity = MaxVelocity * direction;
		AccelerateToVelocity( delta, targetVelocity );
	}
}