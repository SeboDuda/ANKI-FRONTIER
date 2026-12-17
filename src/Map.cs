using Godot;
using System;

public partial class Map : Control
{
	[Export] private Button closeMapButton;
	[Export] private Button closePanel;
	[Export] private PanelContainer flipUpContainer;
	[Export] private Sprite2D planetSprite;

	private PlanetData data;
	private Tween tween;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		closeMapButton.Pressed += OnCloseMapPressed;
		closePanel.Pressed += OnClosePanelPressed;

		MapPlanet.OnPlanetClicked += OnPlanetSelected;

		flipUpContainer.Hide();
	}

    public override void _ExitTree()
    {
        closeMapButton.Pressed -= OnCloseMapPressed;
		closePanel.Pressed -= OnClosePanelPressed;

		MapPlanet.OnPlanetClicked -= OnPlanetSelected;
    }


	private void OnCloseMapPressed()
	{
		if(GameManager.Instance.IsSelecting)
		{
			GameManager.Instance.IsSelecting = false;
			GetTree().ChangeSceneToFile("res://tscn/MissionControl.tscn");
		}
		else
		{
			GetTree().ChangeSceneToFile("res://tscn/Earth.tscn");
		}
	}

	private void OnPlanetSelected(PlanetData planetClicked)
	{
		data = planetClicked;
		planetSprite.Texture = data.PlanetPreview;

		// stops any rogue flip animation
		tween?.Kill();
		// show panel and set the pivot point on the bottom
		flipUpContainer.Show();
		flipUpContainer.PivotOffset = new Vector2(flipUpContainer.Size.X / 2f, flipUpContainer.Size.Y);
		// starts retracted and shoots up to original size
		flipUpContainer.Scale = new Vector2(1f, 0.05f);
		tween = CreateTween();
		tween.SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(flipUpContainer, "scale:y", 1.0f, 0.35f);
	}

	private void OnClosePanelPressed()
	{
		tween.Kill();
		flipUpContainer.PivotOffset = new Vector2(flipUpContainer.Size.X / 2f, flipUpContainer.Size.Y);
		// retract back down to the bottom edge and hide
		tween = CreateTween();
		tween.SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
		tween.TweenProperty(flipUpContainer, "scale:y", 0.0f, 0.14f);
		tween.TweenCallback(Callable.From(() => flipUpContainer.Hide()));
	}
}
