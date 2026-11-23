using Godot;
using System;

public partial class Hangar : Control
{
	[Export] private Button _backButton;
	[Export] private Button _prevButton;
	[Export] private Button _nextButton;

	[Export] public StarVehicleBlueprint[] AvailableRockets { get; set; } = [];

	[Export] private Label _nameLabel;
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

		UpdateDisplay();
	}

	public override void _ExitTree()
	{
		_backButton.Pressed -= OnBackPressed;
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

	private void UpdateDisplay()
	{
		if (AvailableRockets.Length == 0) return;

		StarVehicleBlueprint vehicle = AvailableRockets[_currentRocketIndex];

		_rocketPreview.Texture = vehicle.RocketTexture;
		_nameLabel.Text = vehicle.RocketName;

		string cargoLine = vehicle.MaxCargo > 0 ? $"\nMax Cargo: {vehicle.MaxCargo}" : "";
		_statsLabel.Text = $"Cost: ${vehicle.Cost}\nMaxDistance: {vehicle.MaxDistance}{cargoLine}\n\n{vehicle.Description}";
	}

	private void OnBuildPressed()
	{
		if (AvailableRockets.Length == 0) return;

		StarVehicleBlueprint chosenRocket = AvailableRockets[_currentRocketIndex];
		GD.Print($"Selected: {chosenRocket.RocketName}");
	}
}
