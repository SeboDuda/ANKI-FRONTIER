using Godot;
using System;

public partial class MissionControl : Control
{

	private string _selectedDestination = "";
	private readonly string[] _destinationNames = {"Moon", "Mars", "Phobos", "Deimos", "Callisto", "Station"};

	[Export] private GridContainer _destGrid;
	[Export] public StarVehicleBlueprint[] AvailableRockets { get; set; } = [];
	[Export] private TextureRect _rocketTexture;

	[Export] private Label _nameLabel;
	[Export] private Label _descLabel;
	[Export] private Label _destLabel;

	[Export] private Button _nextButton;
	[Export] private Button _prevButton;
	[Export] private Button _launchButton;
	[Export] private Button _pickButton;

	private int currentRocketIndex = 0;

	private Button _backButton;


	// subscribes to functions, gets info about the grid buttons
	// assigns each button its destination name
	public override void _Ready()
	{
		_backButton = GetNodeOrNull<Button>("%Back");

		_backButton.Pressed += OnBackPressed;
		_nextButton.Pressed += OnNextPressed;
		_prevButton.Pressed += OnPrevPressed;
		_pickButton.Pressed += OnPickPressed;
		_launchButton.Pressed += OnLaunchPressed;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged += UpdateDisplay;
		}

		var _gridButtons = _destGrid.GetChildren();
		for(int i = 0; i < _gridButtons.Count; i++)
		{
			if (_gridButtons[i] is Button btn && i < _destinationNames.Length)
			{
				string selectedName = _destinationNames[i];
				btn.Toggled += (bool isPressed) => OnDestinationToggled(isPressed, selectedName);
			}
		}
	}

	//unsubscribes from not longer important functions when exiting scene
    public override void _ExitTree()
    {
        _backButton.Pressed -= OnBackPressed;
		_nextButton.Pressed -= OnNextPressed;
		_prevButton.Pressed -= OnPrevPressed;
		_pickButton.Pressed -= OnPickPressed;
		_launchButton.Pressed -= OnLaunchPressed;

		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged -= UpdateDisplay;
		}
    }

	//launches rocket
	private void OnLaunchPressed()
	{
		// launch rocket and change to earth scene for the animation
	}
	
	//switches to a scene where you pick a destination
	private void OnPickPressed()
	{
		// change to map scene
	}

	//cycles rocket previews
	private void OnNextPressed()
	{
		if (AvailableRockets.Length == 0) return;
		currentRocketIndex = Mathf.Wrap(currentRocketIndex + 1, 0, AvailableRockets.Length);
		UpdateDisplay();
	}

	private void OnPrevPressed()
	{
		if (AvailableRockets.Length == 0) return;
		currentRocketIndex = Mathf.Wrap(currentRocketIndex - 1, 0, AvailableRockets.Length);
		UpdateDisplay();
	}

	//updates any dynamic variables on screen like destination, rockets etc...
	private void UpdateDisplay()
	{
		if (AvailableRockets.Length == 0) return;

		_destLabel.Text = $"Fly to: {_selectedDestination}";

		StarVehicleBlueprint vehicle = AvailableRockets[currentRocketIndex];
		int ownedCount = GameManager.Instance?.GetOwnedCount(vehicle) ?? 0;

		_rocketTexture.Texture = vehicle.RocketTexture;
		_nameLabel.Text = vehicle.RocketName;
		_descLabel.Text = $"Hello";
		
	}

	//exits out of the screen back to earth
	private void OnBackPressed()
	{
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}

	//selecting the grid buttons on the bottom
	private void OnDestinationToggled(bool isPressed, string selectedName)
	{
		if (isPressed)
		{
			_selectedDestination = selectedName;
		}
	}
}
