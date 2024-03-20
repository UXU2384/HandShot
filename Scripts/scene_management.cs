using Godot;
using System;

public partial class scene_management : Node
{
    private Finish finish;
    private TimeLabel timer;
    private MagicGrassland scene;
    public override void _Ready()
    {
        finish = GetNode<Finish>("UserInterface/Finish");
        timer = GetNode<TimeLabel>("UserInterface/TimeLabel");
        scene = GetNode<MagicGrassland>("MagicGrassland");
    }
    private void _on_player_died()
    {
        var hour = timer.hour;
        var minute = timer.minute;
        var seconds = timer.seconds;

        finish.Settlement(hour, minute, seconds, scene.score);
    }
}
