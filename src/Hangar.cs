using Godot;
using System;

public partial class Hangar : Control
{
	[Export] private Button _backButton;
	[Export] private Button _prevButton;
	[Export] private Button _nextButton;
	[Export] private Button _missionControlButton;

	[Export] public StarVehicleBlueprint[] AvailableRockets { get; set; } = [];

	[Export] private Label _nameLabel;
	[Export] private Label _creditsLabel;
	[Export] private Label _statsLabel;
	[Export] private Button _buildButton;
	[Export] private TextureRect _rocketPreview;

	private int _currentRocketIndex = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_backButton.Pressed += OnBackPressed;
		_prevButton.Pressed += OnPrevPressed;
		_nextButton.Pressed += OnNextPressed;
		_buildButton.Pressed += OnBuildPressed;
		_missionControlButton.Pressed += OnMissionControlPressed;

		_missionControlButton.Disabled = true;

		//Listen for OnDataChanged?.Invoke(); and update display if true
		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged += UpdateDisplay;
		}

		UpdateDisplay();
	}

	public override void _ExitTree()
	{
		_backButton.Pressed -= OnBackPressed;
		_prevButton.Pressed -= OnPrevPressed;
		_nextButton.Pressed -= OnNextPressed;
		_buildButton.Pressed -= OnBuildPressed;
		_missionControlButton.Pressed -= OnMissionControlPressed;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged -= UpdateDisplay;
		}
	}

	private void OnBackPressed()
	{
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}

	private void OnPrevPressed()
	{
		if (AvailableRockets.Length == 0) return;
		_currentRocketIndex = Mathf.Wrap(_currentRocketIndex - 1, 0, AvailableRockets.Length);
		UpdateDisplay();
	}

	private void OnNextPressed()
	{
		if (AvailableRockets.Length == 0) return;
		_currentRocketIndex = Mathf.Wrap(_currentRocketIndex + 1, 0, AvailableRockets.Length);
		UpdateDisplay();
	}

	private void OnMissionControlPressed()
	{
		if (AvailableRockets.Length > 0 && GameManager.Instance != null)
		{
			GameManager.Instance.SelectRocket(AvailableRockets[_currentRocketIndex]);
		}

		GetTree().ChangeSceneToFile("res://tscn/MissionControl.tscn");
	}

	private void UpdateDisplay()
	{
		if (AvailableRockets.Length == 0) return;

		StarVehicleBlueprint vehicle = AvailableRockets[_currentRocketIndex];
		int ownedCount = GameManager.Instance?.GetOwnedCount(vehicle) ?? 0;

		if (ownedCount > 0)
		{
			_missionControlButton.Disabled = false;
		}

		_rocketPreview.Texture = vehicle.RocketTexture;
		_nameLabel.Text = $"{vehicle.RocketName} (Owned: {ownedCount})";

		string cargoLine = vehicle.MaxCargo > 0 ? $"\nMax Cargo: {vehicle.MaxCargo}" : "";
		_statsLabel.Text = $"Cost: ${vehicle.Cost}\nMaxDistance: {vehicle.MaxDistance}{cargoLine}\n\n{vehicle.Description}";

		if (GameManager.Instance != null)
		{
			_creditsLabel.Text = $"Credits: ${GameManager.Instance.Credits}";

			bool canAfford = GameManager.Instance.Credits >= vehicle.Cost;
			_buildButton.Disabled = !canAfford;
			_buildButton.Text = $"Build"; 
		}
	}

	private void OnBuildPressed()
	{
		if (AvailableRockets.Length == 0 || GameManager.Instance == null) return;

		StarVehicleBlueprint chosenRocket = (StarVehicleBlueprint)AvailableRockets[_currentRocketIndex].Duplicate();
		GameManager.Instance.BuildRocket(chosenRocket);
	}
}
