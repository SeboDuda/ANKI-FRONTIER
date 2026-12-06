using Godot;
using System;

[GlobalClass]
public partial class PlanetData : Resource
{
    [Export] public string PlanetName { get; set; } = "";
    [Export] public int PlanetDistance { get; set; }
    [Export] public Texture2D PlanetPreview { get; set; }
}
