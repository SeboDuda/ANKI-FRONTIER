using Godot;
using System;

public partial class SettingsMenu : Control
{

	[Export] private Button _closeMenuButton;
	[Export] private Button _menuQuitButton;

	public override void _Ready()
	{
		_closeMenuButton.Pressed += OnCloseMenuButtonPressed;
		_menuQuitButton.Pressed += OnMenuQuitButtonPressed;

		Hide();
	}

	public void Open()
	{
		Show();
	}

	private void OnCloseMenuButtonPressed()
	{
		Hide();
	}

	private void OnMenuQuitButtonPressed()
	{
		GetTree().Quit();
	}

}
