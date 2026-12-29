using Godot;
using System;

public partial class HudScript : CanvasLayer
{

	private Label _locationLabel;
	private Label _creditsLabel;
	private Label _scienceLabel;

	private Control topPanel;
	private Control downContainer;
	private Control bottomBar;

	[Export] private Button _settingsButton;
	[Export] private SettingsMenu _settingsMenu;
	[Export] private Button cycleForwards;
	[Export] private Button cycleBackwards;
	[Export] private Button houseButton;
	[Export] private Button mapButton;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		_locationLabel = GetNodeOrNull<Label>("%Location");
		_creditsLabel = GetNodeOrNull<Label>("%Credits");
		_scienceLabel = GetNodeOrNull<Label>("%SciencePoints");
		topPanel = GetNode<Control>("PanelContainer");
		downContainer = GetNode<Control>("DownContainer");
		bottomBar = GetNode<Control>("MarginContainer");

		_settingsButton.Pressed += OnSettingsButtonPressed;
		houseButton.Pressed += OnHousePressed;
		cycleForwards.Pressed += OnForwardPressed;
		cycleBackwards.Pressed += OnBackwardPressed;
		mapButton.Pressed += OnMapPressed;

		_settingsMenu.OnMenuClosed += OnSettingsClosed;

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

	public override void _ExitTree()
    {
        if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged -= UpdateUI;
		}

		_settingsButton.Pressed -= OnSettingsButtonPressed;
		houseButton.Pressed -= OnHousePressed;
		cycleForwards.Pressed -= OnForwardPressed;
		cycleBackwards.Pressed -= OnBackwardPressed;
		_settingsMenu.OnMenuClosed -= OnSettingsClosed;
		mapButton.Pressed -= OnMapPressed;
    }

	private void OnSettingsButtonPressed()
	{
		SetHudVisible(false);
		_settingsMenu.Open();
	}

	private void OnSettingsClosed()
	{
		SetHudVisible(true);
	}
	
	private void OnHousePressed()
	{
		GameManager.Instance.SetLocation("Earth");
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}

	private void InitializeHUD()
	{
		if(GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged += UpdateUI;
			UpdateUI();
		}
	}

	private void SetHudVisible(bool visible)
	{
		topPanel.Visible = visible;
		downContainer.Visible = visible;
		bottomBar.Visible = visible;
		_settingsButton.Visible = visible;
	}

	private void UpdateUI()
	{
		if (GameManager.Instance == null)
		{
			return;
		}

		if (_locationLabel != null)
		{
			_locationLabel.Text = $"{GameManager.Instance.CurrentLocationName}";
		}

		if (_creditsLabel != null)
		{
			_creditsLabel.Text = $"Credits: {GameManager.Instance.Credits:N0}$";
		}

		if (_scienceLabel != null)
		{
			_scienceLabel.Text = $"Research points: {GameManager.Instance.SciencePoints:N0}";
		}
	}

	private void OnMapPressed()
	{
		GameManager.Instance.IsSelecting = false;
		GameManager.Instance.LastSceneFile = GetTree().CurrentScene.SceneFilePath;
		GetTree().ChangeSceneToFile("res://tscn/Map.tscn");
	}

	private void OnForwardPressed()
	{
		if (GameManager.Instance == null) return;
		GameManager.Instance.CyclePlanets(1);
		SwitchToPlanet();
	}

	private void OnBackwardPressed()
	{
		if (GameManager.Instance == null) return;
		GameManager.Instance.CyclePlanets(-1);
		SwitchToPlanet();
	}

	private void SwitchToPlanet()
	{
		var manager = GameManager.Instance;
		if (manager.OwnedRockets.Count == 0) return;

		StarVehicleBlueprint viewedRocket = manager.OwnedRockets[manager.CurrentPlanetIndex];
		
		if (viewedRocket.CurrentLocation == null)
		{
			GameManager.Instance.SetLocation("Earth");
			GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
		}
		else
		{
			GameManager.Instance.SetLocation(viewedRocket.CurrentLocation.PlanetName);
			GetTree().ChangeSceneToFile("res://tscn/PlanetScene.tscn");
		}
	}

}
