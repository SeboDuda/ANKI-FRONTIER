using Godot;
using System;

public partial class CollisionCheck : Area2D
{
	// Called when the node enters the scene tree for the first time.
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

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
		{
			GetViewport().SetInputAsHandled();

			if(Name == "Hangar")
			{
				return;
			}
			else if(Name == "MissionControl")
			{
				GetTree().ChangeSceneToFile("res://tscn/MissionControl.tscn");
			}
		}
    }
}
