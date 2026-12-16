using Godot;
using System;

public partial class Map : Control
{
	[Export] private Button closeMapButton;
	[Export] private Button closePanel;
	[Export] private PanelContainer flipUpContainer;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		closeMapButton.Pressed += OnCloseMapPressed;
	}

	private void OnCloseMapPressed()
	{
		if(GameManager.Instance.IsSelecting == true){
			GetTree().ChangeSceneToFile("res://tscn/MissionControl.tscn");
		}
		else
		{
			GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
		}
	}

	private void OnPlanetSelected()
	{
		
	}
}
