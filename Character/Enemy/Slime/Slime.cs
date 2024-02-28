using Godot;
using System;
using Battle;
using System.Collections.Generic;
public partial class Slime : CharacterBody2D, IDamageable
{
	private float speed = 50f;
	public Ability Ability { get; private set; }
	public Stats Stats { get; set; }

	private Player player;
	private EnemyState enemyState = EnemyState.Chase;
	private double atkInternal = 1, deltaTime = 0;
	private AnimatedSprite2D sprite;
	public override void _Ready()
	{
		Ability = new Ability(10, 0, 20);
		Stats = new Stats(Ability);

		player = Player.instance;
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}
	public override void _Process(double delta)
	{
		deltaTime += delta;
	}
	public override void _PhysicsProcess(double delta)
	{
		switch (enemyState)
		{
			case EnemyState.Chase:
				var direction = Position.DirectionTo(player.Position).Normalized();
				if (direction.X < 0)
				{
					// 朝左
					sprite.FlipH = false;
				}
				else if (direction.X > 0)
				{
					// 朝右
					sprite.FlipH = true;
				}
				Velocity = direction * speed;
				MoveAndSlide();

				if (deltaTime > atkInternal)
				{
					Attack();
				}
				break;
			case EnemyState.Died:
				SetCollisionLayerValue(1, false);

				Tween tween = CreateTween();
				tween.TweenProperty(sprite, "modulate:a", 0, 1f);
				tween.TweenCallback(Callable.From(QueueFree));
				break;
			default:
				enemyState = EnemyState.Idle;
				break;
		}
	}
	private void Attack()
	{
		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			if (GetSlideCollision(i).GetCollider() is IDamageable target)
			{
				target.TakeDamage(Stats.TotalAtk);
				deltaTime = 0;
				break;
			}
		}
	}
	public void TakeDamage(int damage)
	{
		damage -= Stats.TotalDef;
		Stats.LossHp(this, damage);
		if (Stats.CurrentHp <= 0)
		{
			enemyState = EnemyState.Died;
		}
	}

}
