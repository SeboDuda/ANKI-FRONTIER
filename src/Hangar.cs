using Godot;
using System;

public partial class Hangar : Control
{
	[Export] private Button _backButton;
	[Export] private Button _prevButton;
	[Export] private Button _nextButton;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_backButton.Pressed += OnBackPressed;
	}

	public override void _ExitTree()
	{
		_backButton.Pressed -= OnBackPressed;
	}

	private void OnBackPressed()
	{
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}
}
