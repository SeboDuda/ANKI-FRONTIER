using Godot;
using System;

public partial class MapPlanet : Area2D
{
	public static event Action<PlanetData> OnPlanetClicked;

	[Export] public PlanetData data;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		InputEvent += OnAreaInputEvent;
	}

	private void OnAreaInputEvent(Node viewport, InputEvent @event, long shapeIdx)
	{
		if(@event is InputEventMouseButton mouseBtn && mouseBtn.ButtonIndex == MouseButton.Left && !mouseBtn.Pressed && !CameraScript.isDragging)
		{
			if (data != null)
			{
				OnPlanetClicked?.Invoke(data);
			}
			else
			{
				GD.PushWarning($"{Name} was clicked, but no PlanetData resource is asigned!");
			}
		}
	}
}
