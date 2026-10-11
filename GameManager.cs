using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{

	public static GameManager Instance{ get; private set; }

	public string CurrentLocationName {get; private set; } = "Earth";

	public long Credits {get; private set; } = 10000;

	public long SciencePoints {get; private set; } = 0;

	public Dictionary<string, int> Resources { get; private set; } = new Dictionary<string, int>();

	public event Action OnDataChanged;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Creates Singleton but only 1
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			QueueFree(); //Deletes Singleton duplicates;
		}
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

	public void AddSP(long Amount)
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
}
