using Godot;
using System;
using Battle;
public partial class MagicForest : Area2D
{
	[Export]
	public PackedScene[] Mobs { get; set; }
	private PathFollow2D mobSpawnLocation;
	private EventHandler eventHandler;
	public override void _Ready()
	{
		mobSpawnLocation = GetNode<PathFollow2D>("MobPath2D/PathFollow2D");
	}
	private void _on_out_boundary(Node2D body)
	{
		body.QueueFree();
	}
	private void _on_mob_timer_timeout()
	{
		PackedScene selectedMonster = Mobs[GD.RandRange(0, Mobs.Length - 1)];

		var mob = selectedMonster.Instantiate() as Node2D;
		mobSpawnLocation.ProgressRatio = GD.Randf();
		mob.Position = mobSpawnLocation.Position;
		if (mob is IDamageable damageable)
		{
		}
		AddChild(mob);
	}
}
