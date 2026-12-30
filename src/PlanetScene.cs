using Godot;
using System;

public partial class PlanetScene : Node2D
{
	[Export] private Sprite2D BackgroundSprite;

	[Export] private Sprite2D RocketLanding;
	[Export] private Area2D RocketLandingArea;

	[Export] private Sprite2D OutpostSprite;
	[Export] private Area2D OutpostArea;

	private StarVehicleBlueprint currentRocket;
	private PlanetData currentPlanet;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (GameManager.Instance == null) return;
		//if (GameManager.Instance.SelectedDestination == null || GameManager.Instance.OwnedRockets.Count == 0) doesnt work cause i dont update selecteddestination when switching scenes
		if(GameManager.Instance.OwnedRockets.Count == 0)
		{
			GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
			return;
		}

		currentRocket = GameManager.Instance.OwnedRockets[GameManager.Instance.CurrentPlanetIndex];
		currentPlanet = currentRocket.CurrentLocation;

		if (currentPlanet == null)
		{
			GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
			return;
		}

		GameManager.Instance.SetLocation(currentPlanet.PlanetName);
		UpdateUI();
	}

	private void UpdateUI()
	{
		if (currentPlanet == null) return;

		BackgroundSprite.Texture = currentPlanet.PlanetSurface;
		
		bool existsRocket = currentRocket != null && currentRocket.CurrentLocation.PlanetName == currentPlanet.PlanetName;
		if (existsRocket)
		{
			RocketLanding.Texture = currentRocket.RocketTexture; 
			RocketLandingArea.Show();
		}
		else
		{
			RocketLandingArea.Hide();
		}

		if (currentPlanet.hasOutpost)
		{
			OutpostArea.Show();
		}
		else
		{
			OutpostArea.Hide();
		}
	}

}
