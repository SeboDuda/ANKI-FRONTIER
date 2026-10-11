using Godot;
using System;

public partial class HudScript : CanvasLayer
{

	private Label _locationLabel;
	private Label _creditsLabel;
	private Label _scienceLabel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		_locationLabel = GetNodeOrNull<Label>("%Location");
		_creditsLabel = GetNodeOrNull<Label>("%Credits");
		_scienceLabel = GetNodeOrNull<Label>("%SciencePoints");

		GD.Print($"[HUD] Location Node: {_locationLabel?.Name ?? "NULL"} (Instance ID: {_locationLabel?.GetInstanceId()})");
        GD.Print($"[HUD] Credits Node:  {_creditsLabel?.Name ?? "NULL"} (Instance ID: {_creditsLabel?.GetInstanceId()})");
        GD.Print($"[HUD] Science Node:  {_scienceLabel?.Name ?? "NULL"} (Instance ID: {_scienceLabel?.GetInstanceId()})");

		if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged += UpdateUI;
			GD.Print("This happened");
		}

		UpdateUI();
		GD.Print("This happened too");
	}

    public override void _ExitTree()
    {
        if (GameManager.Instance != null)
		{
			GameManager.Instance.OnDataChanged -= UpdateUI;
			GD.Print("This ran sometime...");
		}
    }

	private void UpdateUI()
	{
		if (GameManager.Instance == null)
		{
			GD.Print("GameManager instance was null;");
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
