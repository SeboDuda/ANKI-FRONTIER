using Godot;
using System;

public partial class SettingsMenu : Control
{
	public event Action OnMenuClosed;

	[Export] private Button _closeMenuButton;
	[Export] private Button _menuQuitButton;

	public override void _Ready()
	{
		_closeMenuButton.Pressed += OnCloseMenuButtonPressed;
		_menuQuitButton.Pressed += OnMenuQuitButtonPressed;

		Hide();
	}

    public override void _ExitTree()
    {
        _closeMenuButton.Pressed -= OnCloseMenuButtonPressed;
		_menuQuitButton.Pressed -= OnMenuQuitButtonPressed;
    }


	public void Open()
	{
		Show();
	}

	private void OnCloseMenuButtonPressed()
	{
		Hide();
		OnMenuClosed?.Invoke();
	}

	private void OnMenuQuitButtonPressed()
	{
		GetTree().Quit();
	}

}
