using Godot;
using System;
using System.Collections.Generic;

public partial class MissionControl : Control
{
	[Export] private GridContainer _destGrid;
	public List<StarVehicleBlueprint> AvailableRockets => GameManager.Instance?.OwnedRockets ?? new();
	[Export] public PlanetData[] Planets {get; set; } = [];
	private PlanetData _selectedPlanet = null;

	
	[Export] private TextureRect _planetTexture;


	[Export] private Label _nameLabel;
	[Export] private Label _descriptionLabel;
	[Export] private Label _destinationLabel;
	[Export] private Label _locationLabel;


	[Export] private Button _nextButton;
	[Export] private Button _prevButton;
	[Export] private Button _launchButton;
	[Export] private Button _pickButton;
	private Button _backButton;

	private int currentRocketIndex = 0;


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
			_selectedPlanet = GameManager.Instance.SelectedDestination;
			GameManager.Instance.OnDataChanged += UpdateDisplay;
		}

		var _gridButtons = _destGrid.GetChildren();
		for(int i = 0; i < _gridButtons.Count; i++)
		{
			if (_gridButtons[i] is Button btn)
			{
				if (i == 4)
				{
					btn.Disabled = true;
					continue;
				}
				if (i < Planets.Length)
				{
					PlanetData selectedPlanet = Planets[i];
					btn.Toggled += (bool isPressed) => OnDestinationToggled(isPressed, selectedPlanet);

					if (_selectedPlanet == selectedPlanet)
					{
						btn.SetPressedNoSignal(true);
					}
				}
			}
		}

		UpdateDisplay();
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

	//transfers rocket into new scene, has to change state, check for astronaut (at least 1),
	private void OnLaunchPressed()
	{
		if (AvailableRockets.Count == 0 || _selectedPlanet == null) return;

		StarVehicleBlueprint vehicle = AvailableRockets[currentRocketIndex];

		if (vehicle.CurrentLocation != null || vehicle.MaxDistance < _selectedPlanet.PlanetDistance) return;

		vehicle.CurrentLocation = _selectedPlanet;
		GameManager.Instance.SelectedDestination = null;
		GameManager.Instance.CurrentPlanetIndex = currentRocketIndex;
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}
	
	//switches to a scene where you pick a destination
	private void OnPickPressed()
	{
		GameManager.Instance.IsSelecting = true;
		GetTree().ChangeSceneToFile("res://tscn/Map.tscn");
	}

	//cycles rocket previews
	private void OnNextPressed()
	{
		if (AvailableRockets.Count == 0) return;
		currentRocketIndex = Mathf.Wrap(currentRocketIndex + 1, 0, AvailableRockets.Count);
		UpdateDisplay();
	}

	private void OnPrevPressed()
	{
		if (AvailableRockets.Count == 0) return;
		currentRocketIndex = Mathf.Wrap(currentRocketIndex - 1, 0, AvailableRockets.Count);
		UpdateDisplay();
	}

	//updates any dynamic variables on screen like destination, rockets etc...
	private void UpdateDisplay()
	{
		if (AvailableRockets.Count == 0)
		{
			_destinationLabel.Text = _selectedPlanet == null ? "Fly to: No Planet Selected" : $"Fly to: {_selectedPlanet.PlanetName}";
			_planetTexture.Texture = null;
			_nameLabel.Text = "No rockets bought!";
			_descriptionLabel.Text = "Build a rocket first, then come back!";
			_launchButton.Disabled = true;
			return;
		}

		currentRocketIndex = Mathf.Clamp(currentRocketIndex, 0, AvailableRockets.Count - 1);

		StarVehicleBlueprint vehicle = AvailableRockets[currentRocketIndex];

		//if vehicle on earth => current location becomes null which wont load anything. therefore i want it to load earth texture because its still on earth
		if (vehicle.CurrentLocation == null) 
		{
			_planetTexture.Texture = GD.Load<Texture2D>("res://sprites/Earth 16x16.png");
			_locationLabel.Text = "Location: Earth";
		} else
		{
			_planetTexture.Texture = vehicle.CurrentLocation.PlanetPreview;
			_locationLabel.Text = $"Location: {vehicle.CurrentLocation.PlanetName}";
			_launchButton.Disabled = true;
		}

		_nameLabel.Text = vehicle.RocketName;

		if (_selectedPlanet == null)
		{
			_destinationLabel.Text = "Fly to: No Planet Selected";
			_descriptionLabel.Text = $"Rockets maximum range: {vehicle.MaxDistance}.";
			_launchButton.Disabled = true;
		}
		else
		{
			bool isOnEarth = vehicle.CurrentLocation == null;
			bool willReach = vehicle.MaxDistance >= _selectedPlanet.PlanetDistance;
			_destinationLabel.Text = $"Fly to: {_selectedPlanet.PlanetName}";
			_descriptionLabel.Text = $"Rockets maximum range: {vehicle.MaxDistance} AU.\n\nHolding 0 out of {vehicle.MaxCrew} people.";
			
			_launchButton.Disabled = !(isOnEarth && willReach);
		}
	}

	//exits out of the screen back to earth
	private void OnBackPressed()
	{
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}

	//selecting the grid buttons on the bottom
	private void OnDestinationToggled(bool isPressed, PlanetData planet)
	{
		if (isPressed)
		{
			_selectedPlanet = planet;
		} 
		else if (_selectedPlanet == planet)
		{
			_selectedPlanet = null;
		}
		if (GameManager.Instance != null)
		{
			GameManager.Instance.SelectedDestination = _selectedPlanet;
		}
		
		UpdateDisplay();
	}
}
