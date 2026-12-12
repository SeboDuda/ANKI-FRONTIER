using Godot;
using System;

public partial class CameraScript : Camera2D
{

	bool isPressed = false;
	public static bool isDragging = false;

	Vector2 startDrag;
	[Export] float dragBoundary = 8f;
	[Export] bool StartAtLeft = false;

	float LimitR = 320;
	float LimitL = -320;

    public override void _Ready()
    {
        if (StartAtLeft == true)
		{
			Position = new Vector2(LimitL, Position.Y);
		}
    }

    public override void _Input(InputEvent @event)
    {
		if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
		{
			isPressed = mouseButton.Pressed;

			if (isPressed)
			{
				// mark start of the position
				startDrag = mouseButton.Position;
				isDragging = false;
			}
		}	

		if (@event is InputEventMouseMotion mouseMotion && isPressed)
		{
			if(mouseMotion.Position.DistanceTo(startDrag) > dragBoundary)
			{
				isDragging = true;
			}

			if (isDragging)
			{
				Position = new Vector2(Mathf.Clamp(Position.X - mouseMotion.Relative.X, LimitL, LimitR), Position.Y);
			}
		}
	}
}
