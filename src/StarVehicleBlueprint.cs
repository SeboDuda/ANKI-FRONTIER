using Godot;
using System;

[GlobalClass]
public partial class StarVehicleBlueprint : Resource
{
    public PlanetData CurrentLocation { get; set; } = null;
    [Export] public string RocketName { get; set; } = "";
    [Export] public int Cost { get; set; }
    [Export] public int MaxDistance { get; set; }
    [Export] public int MaxCargo { get; set; }
    [Export] public int MaxCrew { get; set; }
    [Export] public Texture2D RocketTexture { get; set; }
    [Export(PropertyHint.MultilineText)] public string Description = "";
    
}
