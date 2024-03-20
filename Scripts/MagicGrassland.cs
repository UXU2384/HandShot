using Godot;
using System;
using Battle;
public partial class MagicGrassland : Area2D
{
	[Export]
	public PackedScene[] Mobs { get; set; }
	private PathFollow2D mobSpawnLocation;
	private TimeLabel timer;
	public int score = 0;
	public override void _Ready()
	{
		mobSpawnLocation = GetNode<PathFollow2D>("MobPath2D/PathFollow2D");
		timer = GetNode<TimeLabel>("../UserInterface/TimeLabel");
	}
	private void _on_mob_timer_timeout()
	{
		PackedScene selectedMonster = Mobs[GD.RandRange(0, Mobs.Length - 1)];

		var mob = selectedMonster.Instantiate() as Enemy;
		mobSpawnLocation.ProgressRatio = GD.Randf();
		mob.Position = mobSpawnLocation.Position;

		mob.OnEnemyDied += OnMobDied;
		mob.OnEnemyDied += Player.Instance.KillEnemy;

		int time = timer.GetTotalSeconds();
		mob.Level += time / 15;
		AddChild(mob);
	}
	private void _on_out_boundary(Node2D body)
	{
		body.QueueFree();
	}
	private void OnMobDied(int exp)
	{
		score += exp;
	}
}
