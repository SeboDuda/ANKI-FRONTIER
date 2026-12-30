using Godot;
using System;

[GlobalClass]
public partial class PlanetData : Resource
{
    [Export] public string PlanetName { get; set; } = "";
    [Export] public int PlanetDistance { get; set; }
    [Export] public Texture2D PlanetPreview { get; set; }
    [Export] public Texture2D PlanetSurface { get; set; }
    [Export] public bool hasOutpost { get; set; }
    [Export] public bool hasWorkshop { get; set; }
    [Export] public bool hasHydroponics { get; set; }
    [Export] public bool hasColony { get; set; } = false;
}
