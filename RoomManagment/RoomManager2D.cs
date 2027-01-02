using System.Diagnostics;
using Godot;

namespace DragonXVI.XVIGodot.RoomManagment;

/// <summary>
/// Node that acts like a mini scene tree.
/// Tracks a current room that you can change easily.
/// </summary>
[GlobalClass, Tool]
public partial class RoomManager2D : Node2D
{
	[Signal]
	public delegate void RoomChangedEventHandler( Node2D newRoom );
	
	[Export]
	public Node2D? CurrentRoom
	{
		private set;
		get;
	}
	private bool IsRoomPaused = false;

    /// <summary>
    /// Free the current room and replace it with an instance of the provided scene.
    /// </summary>
    /// <param name="scene">The scene to change to.</param>
    public void ChangeRoomToScene( PackedScene scene )
	{
		Debug.Assert( scene.CanInstantiate() );
		
		CurrentRoom?.QueueFree();
		Node newRoom = scene.Instantiate();
		Debug.Assert( newRoom is Node2D );
		CurrentRoom = (Node2D)newRoom;
		if ( IsRoomPaused ) XVIFuncs.SetNodeEnabled( CurrentRoom, false );
		AddChild( newRoom );
		
		EmitSignal( SignalName.RoomChanged, newRoom );
	}
	private static readonly StringName namePackedScene = "PackedScene";
    /// <summary>
    /// Same as ChangeRoomToScene, but this one loads the file for you.
    /// </summary>
    /// <param name="roomFilePath">Path to the PackedScene file of the new room.</param>
    public void ChangeRoomToFile( string roomFilePath )
	{
		PackedScene roomScene = ResourceLoader.Load<PackedScene>( roomFilePath, namePackedScene );
		ChangeRoomToScene( roomScene );
	}

    /// <summary>
    /// Pauses the current room.
	/// Room pause state is preserved through room changes.
    /// </summary>
    public void PauseRoom()
	{
		IsRoomPaused = true;
		if ( CurrentRoom is not null ) XVIFuncs.SetNodeEnabled( CurrentRoom, false );
	}
    /// <summary>
    /// Resumes the current room.
	/// Room pause state is preserved through room changes.
    /// </summary>
    public void UnpauseRoom()
	{
		IsRoomPaused = false;
		if ( CurrentRoom is not null ) XVIFuncs.SetNodeEnabled( CurrentRoom, true );
	}
}