using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class GameManager : Node
{

	public static GameManager Instance{ get; private set; }

	public string CurrentLocationName {get; private set; } = "Earth";
	public string LastSceneFile {get; set;} = "res://tscn/Earth.tscn";

	public long Credits {get; private set; } = 500;

	public long SciencePoints {get; private set; } = 10;

	public Dictionary<string, int> Resources { get; private set; } = new Dictionary<string, int>();

	public int RocketAmmount = 0;

	public event Action OnDataChanged;

	public bool IsSelecting = false;

	public List<StarVehicleBlueprint> OwnedRockets { get; set; } = new List<StarVehicleBlueprint>();
	public StarVehicleBlueprint SelectedRocket { get; private set; }
	public PlanetData SelectedDestination = null;

	//its a bit misleading, but it actually tracks which rocket im on, im using it while cycling ownedrockets... idk why i name stuff like i do
	public int CurrentPlanetIndex { get; set; } = 0;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Creates Autoload but only 1
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			QueueFree(); //Deletes Autoload duplicates;
		}
	}

	//Called when building a rocket
	public bool BuildRocket(StarVehicleBlueprint blueprint)
	{
		if (blueprint == null) return false;

		if (SpendCredits(blueprint.Cost))
		{
			OwnedRockets.Add(blueprint);
			RocketAmmount = OwnedRockets.Count;

			if (SelectedRocket == null) { SelectedRocket = blueprint; }

			OnDataChanged?.Invoke();
			return true;
		}

		return false;
	}

	//Sets which rocket to select in Mission Control
	public void SelectRocket(StarVehicleBlueprint blueprint)
	{
		if (blueprint == null) return;

		var clone = OwnedRockets.FirstOrDefault(r => r.RocketName == blueprint.RocketName);
		if (clone != null)
		{
			SelectedRocket = clone;
			OnDataChanged?.Invoke();
		}
	}

	//Called when rocket finishes a mission
	public void DiscardRocket(StarVehicleBlueprint blueprint)
	{
		if (blueprint == null) return;

		if (OwnedRockets.Remove(blueprint))
		{
			RocketAmmount = OwnedRockets.Count;

			if (SelectedRocket == blueprint)
			{
				SelectedRocket = OwnedRockets.Count > 0 ? OwnedRockets[0] : null;
			}
			
			OnDataChanged?.Invoke();
		}
	}

	public int GetOwnedCount(StarVehicleBlueprint blueprint)
	{
		if (blueprint == null) return 0;

		int count = 0;
		foreach (var vehicle in OwnedRockets)
		{
			if (vehicle.RocketName == blueprint.RocketName) count++;
		}
		return count;
	}

	public void CyclePlanets(int direction)
	{
		if (OwnedRockets.Count == 0)
		{
			CurrentPlanetIndex = 0;
			return;
		}

		CurrentPlanetIndex = Mathf.Wrap(CurrentPlanetIndex + direction, 0, OwnedRockets.Count);
		OnDataChanged?.Invoke();
	}

	public void SetLocation(string LocationName)
	{
		CurrentLocationName = LocationName;
		OnDataChanged?.Invoke();
	}

	public void AddCredits(long Amount)
	{
		Credits += Amount;
		OnDataChanged?.Invoke();
	}

	public void AddRP(long Amount)
	{
		SciencePoints += Amount;
		OnDataChanged?.Invoke();
	}

	public bool SpendCredits(long Amount)
	{
		if (Credits >= Amount)
		{
			Credits -= Amount;
			OnDataChanged?.Invoke();
			return true;
		}
		return false;
	}

	public void AddRocket(int ammount)
	{
		RocketAmmount += ammount;
		OnDataChanged?.Invoke();
	}

	public void SubtractRocket(int ammount)
	{
		if(RocketAmmount > 0)
		{
			RocketAmmount -= ammount;
			OnDataChanged?.Invoke();
		} else
		{
			return;
		}
	}
}
