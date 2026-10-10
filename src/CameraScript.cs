using Godot;
using System;

public partial class CameraScript : Camera2D
{

	bool isPressed = false;
    public override void _Input(InputEvent @event)
    {
		if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
		{
			isPressed = mouseButton.Pressed;
		}	

		if (@event is InputEventMouseMotion mouseMotion && isPressed)
		{
			Position = new Vector2(Position.X - mouseMotion.Relative.X, Position.Y);
		}
	}
}
