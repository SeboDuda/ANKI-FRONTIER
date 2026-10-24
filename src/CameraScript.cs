using Godot;
using System;

public partial class CameraScript : Camera2D
{

	bool isPressed = false;

	float LimitR = 640;
	float LimitL = -640;
    public override void _UnhandledInput(InputEvent @event)
    {
		if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
		{
			isPressed = mouseButton.Pressed;
		}	

		if (@event is InputEventMouseMotion mouseMotion && isPressed)
		{
			Position = new Vector2(Mathf.Clamp(Position.X - mouseMotion.Relative.X, LimitL, LimitR), Position.Y);
		}
	}
}
