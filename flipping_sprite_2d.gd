@tool
extends AnimatedSprite2D;
class_name FlippingSprite2D;
## This sprite checks its scale and switches between two frames in an animation.
## This allows you to have a very drag and drop solution to flipping models on
## asymetric characters (eg. Drac's birthmark).
##
## This is an [AnimatedSprite2D], but please dont use it like one. Just add two frames to the default animation.


const DEFAULT := &"default";


## The number of draw frames this should wait to check its scale.
## The default value should be okay, you may wish to turn this down if characters flip quickly or if
## your game is going to have a low fps speed, like 30.
@export var tick_rate: int = 5:
	set( new ):
		tick_rate = maxi( 1, new );


var _facing_right: bool = true;


func _validate_property( property: Dictionary ) -> void:
	const DISABLED: PackedStringArray = [
		"animation",
		"frame",
		"speed_scale",
	];
	
	XVIFuncs.DisablePropertyByListGD( property, DISABLED );

func _get_configuration_warnings() -> PackedStringArray:
	var warnings := PackedStringArray();
	
	if ( sprite_frames ):
		
		var animation_name_count := sprite_frames.get_animation_names().size()
		if ( animation_name_count == 0 ):
			warnings.append( "Sprite frames has no animations, it must have and only have a %s animation." % DEFAULT );
			return warnings;
		if ( animation_name_count > 1 ):
			warnings.append( "Sprite frames has more than one animation, it must only have the %s animation!" % DEFAULT );
			return warnings;
		
		var frame_count := sprite_frames.get_frame_count( DEFAULT );
		if ( frame_count < 2 or frame_count > 2 ):
			warnings.append( "Default animation doesn't have enough frames, or has too many frames! It should only ever have 2 frames." );
	
	return warnings;

func _notification( what: int ) -> void:
	if ( what == NOTIFICATION_EDITOR_POST_SAVE ):
		update_configuration_warnings();

func _init() -> void:
	
	speed_scale = 0.0;

func _ready() -> void:
	
	if ( sprite_frames ):
		sprite_frames.set_animation_speed( DEFAULT, 0.0 );
		play( DEFAULT );

func _process( _delta: float ) -> void:
	var engine_frames_drawn: int = Engine.get_frames_drawn();
	if ( engine_frames_drawn > 0 and engine_frames_drawn % tick_rate != 0 ):
		return;
	
	var current_rotation: float = wrapf( global_rotation_degrees, 0.0, 360.0 );
	var new_face: bool = ( current_rotation < 90.0 or current_rotation > 270.0 );
	if ( new_face != _facing_right ):
		
		_facing_right = new_face;
		frame = 0 if _facing_right else 1;
