using Godot;
using System;

[GlobalClass]
public partial class RocketBlueprint : Resource
{
    [Export] public string RocketName { get; set; } = "Scout-01";
    [Export] public int Cost { get; set; } = 100;
    [Export] public int MaxDistance { get; set; } = 10;
}
