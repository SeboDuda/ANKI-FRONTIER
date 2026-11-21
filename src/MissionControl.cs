using Godot;
using System;

public partial class MissionControl : Control
{

	private string _selectedDestination = "";
	private readonly string[] _destinationNames = {"Moon", "Mars", "Phobos", "Jupiter", "Callisto", "Station"};

	[Export] private GridContainer _destGrid;

	[Export] private Button _makeButton;
	[Export] private Button _launchButton; 

	[Export] public Label _rocketCount;
	private Button _backButton;

	private int RocketInt = 1;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_backButton = GetNodeOrNull<Button>("%Back");

		_backButton.Pressed += OnBackPressed;

		_launchButton.Disabled = true;
		_launchButton.Pressed += OnLaunchPressed;

		_makeButton.Pressed += OnMakePressed;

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

    public override void _ExitTree()
    {
        _backButton.Pressed -= OnBackPressed;
		_launchButton.Pressed -= OnLaunchPressed;
		_makeButton.Pressed -= OnMakePressed;
    }

	private void OnBackPressed()
	{
		GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
	}

	private void OnDestinationToggled(bool isPressed, string selectedName)
	{
		if (isPressed)
		{
			_selectedDestination = selectedName;
			_launchButton.Disabled = false;
		}
	}
	
	private void OnLaunchPressed()
	{
		if (!string.IsNullOrEmpty(_selectedDestination))
		{
			GameManager.Instance.SubtractRocket(RocketInt);
			if(_rocketCount != null)
			{
				_rocketCount.Text = $"You have {GameManager.Instance.RocketAmmount} rockets.";
			}
			
			_launchButton.Disabled = true;
		}
	}

	private void OnMakePressed()
	{
		GameManager.Instance.AddRocket(RocketInt);

		if(_rocketCount != null)
		{
			_rocketCount.Text = $"You have {GameManager.Instance.RocketAmmount} rockets.";
		}
	}
}
