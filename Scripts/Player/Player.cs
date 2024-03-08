using Godot;
using System;
using Battle;
public partial class Player : CharacterBody2D, IDamageable
{
	private static Player instance;
	private Sprite2D[] sprites;

	public static Player Instance
	{
		get { return instance; }
	}
	public override void _Ready()
	{
		instance?.QueueFree();
		instance = this;

		Ability = new Ability(BasicAbility, 1);
		Stats = new Stats(Ability);
		exp = 0;

		skills = new SkillManager[5] { new("pulse_laser", 2), new("laser", 1), new("laser", 1), new("laser", 1), new("laser", 1) };

		GetGameWindowSize();
		CreateFingerSprite();
	}
	public override void _PhysicsProcess(double delta)
	{
		UpdateFingerPositions(calculator.fingerPosition);
		Attack(delta);
	}
}
