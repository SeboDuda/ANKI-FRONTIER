using Godot;
using System;

[GlobalClass]
public partial class rocket_mk1 : Resource
{
    [Export] public string RocketName { get; set; } = "Fly MKI";
    [Export] public int Cost { get; set; } = 100;
    [Export] public int MaxDistance { get; set; } = 10;
}
