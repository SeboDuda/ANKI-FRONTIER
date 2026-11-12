using Godot;
using System;

public partial class HudScript : CanvasLayer
{

	private Label _locationLabel;
	private Label _creditsLabel;
	private Label _scienceLabel;

	[Export] private Button _settingsButton;
	[Export] private SettingsMenu _settingsMenu;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		_locationLabel = GetNodeOrNull<Label>("%Location");
		_creditsLabel = GetNodeOrNull<Label>("%Credits");
		_scienceLabel = GetNodeOrNull<Label>("%SciencePoints");

		_settingsButton.Pressed += OnSettingsButtonPressed;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged += UpdateUI;
			UpdateUI();
		}
		else
		{
			CallDeferred(MethodName.InitializeHUD);
		}

	}

	private void OnSettingsButtonPressed()
	{
		_settingsMenu.Open();
	}

	private void InitializeHUD()
	{
		if(GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged += UpdateUI;
			UpdateUI();
		}
	}

    public override void _ExitTree()
    {
        if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged -= UpdateUI;
		}
    }

	private void UpdateUI()
	{
		if (GameManager.Instance == null)
		{
			return;
		}

		if (_locationLabel != null)
		{
			_locationLabel.Text = $"Location: {GameManager.Instance.CurrentLocationName}";
		}

		if (_creditsLabel != null)
		{
			_creditsLabel.Text = $"Credits: {GameManager.Instance.Credits:N0}€";
		}

		if (_scienceLabel != null)
		{
			_scienceLabel.Text = $"Science Points: {GameManager.Instance.SciencePoints:N0}";
		}
	}

}
