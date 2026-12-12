using Godot;
using System;

public partial class ColorRect_ShaderScript : ColorRect
{
	[Export] public Camera2D Camera;
	[Export] public float ParallaxFactor = 0.15f;

	private ShaderMaterial ShaderMat;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ShaderMat = Material as ShaderMaterial;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Camera != null && ShaderMat != null)
		{
			ShaderMat.SetShaderParameter("camera_offset", Camera.Position * ParallaxFactor);
		} 
	}
}
