using Battle;
using Godot;
using System;

public partial class WaterGun
{
    private Player player;
    private PackedScene packedScene;
    private int atk = 0, level = 1;
    private double cd = 1.2, tick = 0;
    public WaterGun(int level)
    {
        player = Player.Instance;
        packedScene = GD.Load<PackedScene>($"res://Scenes/Skill/pulse_laser.tscn");


        this.level = level;
    }
    public void Trigger()
    {
        var skill = packedScene.Instantiate();
        player.AddChild(skill);

        tick = 0;
    }
}

