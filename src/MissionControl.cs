using Godot;
using System;

public partial class MissionControl : Control
{

	private Button _backButton;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_backButton = GetNodeOrNull<Button>("%Back");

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
