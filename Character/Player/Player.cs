using Godot;
using System;
using Battle;
using System.Collections.Generic;
public partial class Player : CharacterBody2D, IDamageable
{
	public Ability Ability { get; private set; }
	public Stats Stats { get; set; }
	public static Player instance;

	[Signal]
	public delegate void DiedEventHandler();

	private const float toleranceDistance = 10f;

	private Vector2 windowSize, halfWindowSize, scaledWindowSize;
	private Sprite2D[] sprites;
	private SkillManager[] skills;
	private AICalculator calculator;

	private void _on_ai_initialized()
	{
		calculator = AICalculator.Instance;
	}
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
	private void GetGameWindowSize()
	{
		windowSize = DisplayServer.WindowGetSize();
		scaledWindowSize = windowSize / new Vector2(300, 250);
		halfWindowSize = windowSize / 2;
	}
	private void CreateFingerSprite()
	{
		sprites = new Sprite2D[5];
		for (int i = 0; i < sprites.Length; i++)
		{
			sprites[i] = new Sprite2D
			{
				Texture = new CanvasTexture(),
				Scale = new Vector2(20, 20)
			};
			AddChild(sprites[i]);
		}
	}
	private void TriggerSkill()
	{
		int index = 0;
		foreach (var skill in skills)
		{
			skill.Trigger(sprites[index]);
		}
	}
	private void UpdateFingerPositions(float[][] fingerPositions)
	{
		int index = 1;
		foreach (var sprite in sprites)
		{
			var fingerVector2 = new Vector2(fingerPositions[index * 4][0], fingerPositions[index * 4][1]) * scaledWindowSize - halfWindowSize;
			if (sprite.Position.DistanceTo(fingerVector2) > toleranceDistance)
			{
				sprite.Position = fingerVector2;
				// sprite.LookAt(sprite.Position * 2);
			}
			index++;
		}
	}
	private void Attack(double delta)
	{
		int index = 0;
		foreach (var skill in skills)
		{
			skill.Tick(delta);
			if (skill.Cooldown())
			{
				skill.Trigger(sprites[index]);
			}
			index++;
		}
	}
	public void TakeDamage(int damage)
	{
		damage -= Stats.TotalDef;
		Stats.LossHp(this, damage);
		if (Stats.CurrentHp <= 0)
		{
			EmitSignal(SignalName.Died);
			QueueFree();
			GetTree().Paused = true;
		}
	}
}
