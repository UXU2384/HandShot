using Godot;
using System;
using Battle;
public partial class Player : CharacterBody2D, IDamageable
{
	public Ability Ability { get; set; }
	public Stats Stats { get; set; }
	public static Player instance;

	[Signal]
	public delegate void DiedEventHandler();

	private Sprite2D[] sprites;
	private SkillManager[] skills;

	public static Player Instance
	{
		get { return instance; }
	}
	public override void _Ready()
	{
		instance?.QueueFree();
		instance = this;

		Ability = new Ability(10, 0, 200);
		Stats = new Stats(Ability);

		skills = new SkillManager[5] { new("pulse_laser", 2), new("laser", 1), new("laser", 1), new("laser", 1), new("laser", 1) };

		GetGameWindowSize();
		CreateFingerSprite();
		TriggerSkill();
	}
	public override void _PhysicsProcess(double delta)
	{
		UpdateFingerPositions(calculator.fingerPosition);
		Attack(delta);
	}
}
