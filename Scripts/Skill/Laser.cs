using Godot;
using System;
using Battle;

public partial class Laser : RayCast2D
{
	protected IDamageable parent;
	public int Level = 1;
	protected int atk = 0;
	protected double magnification = 0.2;
	protected double atkInternal = 0.1, deltaTime = 0;
	protected bool attacking = true;
	protected Vector2 EndPoint;
	protected Node2D target;

	public override void _Ready()
	{
		SetParent();
		atk = (int)(parent.Stats.TotalAtk * magnification);
		GetNode<Timer>("Timer").Start();
	}
	private void SetParent()
	{
		if (GetParent() is IDamageable damageable)
		{
			parent = damageable;
		}
		else
		{
			target = GetParent<Node2D>();
			parent = GetNode<IDamageable>("../..");

			GetParent().RemoveChild(this);
			if (parent is Node2D parent2D)
			{
				parent2D.AddChild(this);
			}

			LookAt(target.Position);
		}
	}
	public override void _Process(double delta)
	{
		deltaTime += delta;
	}
	public override void _PhysicsProcess(double delta)
	{
		LookAt(target.Position);
		HandleCollisionAndEffects();
	}
	protected virtual void HandleCollisionAndEffects()
	{
		var endParticles = GetNode<GpuParticles2D>("EndParticles2D");
		if (IsColliding())
		{
			EndPoint = ToLocal(GetCollisionPoint());
			endParticles.Emitting = true;
			endParticles.Position = EndPoint;

			if (deltaTime >= atkInternal && attacking)
			{
				deltaTime = 0;
				DealDamageToTarget();
			}
		}
		else
		{
			endParticles.Emitting = false;
			EndPoint.X = 800;
		}
		var line2D = GetNode<Line2D>("Line2D");
		line2D.SetPointPosition(1, EndPoint);
	}
	protected virtual void DealDamageToTarget()
	{
		if (GetCollider() is IDamageable target)
		{
			target.TakeDamage(atk);
		}
	}
	private void _on_timer_timeout()
	{
		attacking = false;

		Tween tween = CreateTween();
		tween.TweenProperty(this, "scale:y", 0, 1f);
		tween.TweenCallback(Callable.From(QueueFree));
	}
}
