using Godot;
using System;

public partial class MainMenu : Control
{

	private Button _startButton;
	private Button _loadButton;
	private Button _creditsButton;
	private Button _quitButton;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_startButton = GetNodeOrNull<Button>("%Start");
		_loadButton = GetNodeOrNull<Button>("%Load");
		_creditsButton = GetNodeOrNull<Button>("%Credits");
		_quitButton = GetNodeOrNull<Button>("%Quit");

		_startButton.Pressed += OnStartPressed;
		_quitButton.Pressed += OnQuitPressed;
		
	}

    public override void _ExitTree()
    {
        _startButton.Pressed -= OnStartPressed;
		_quitButton.Pressed -= OnQuitPressed;
    }

	private void OnStartPressed()
	{
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}
	
	private void OnQuitPressed()
	{
		GetTree().Quit();
	}
	
}
