using Godot;
using System;

public partial class CollisionCheck : Area2D
{
	bool buildingPressed = false;
	public override void _Ready()
	{
		if(Name == "Hangar")
		{
			
		}
		else if(Name == "MissionControl")
		{
			
		}
		else return;
	}

	// reset this bool to false if I press anywhere, fixes pressing start game and ending up in MC building
    public override void _Input(InputEvent @event)
    {
        if(@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
		{
			buildingPressed = false;
		}
    }


    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
		{
			// if you press, you press
			if (mouseButton.Pressed)
			{
				buildingPressed = true;
			}
			
			// if you press and CameraScript notices youre not dragging, you press whatever
			else if (buildingPressed && !CameraScript.isDragging)
			{
				if (Name == "Hangar")
				{
					GetTree().ChangeSceneToFile("res://tscn/Hangar.tscn");
				}
				
				else if (Name == "MissionControl")
				{
					GetTree().ChangeSceneToFile("res://tscn/MissionControl.tscn");
				}
			}
		}
    }
}
