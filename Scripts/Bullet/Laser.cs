using Godot;
using Battle;

public partial class Laser : RayCast2D, IBullet
{
	protected IDamageable parent;
	protected int atk = 0;
	public double Magnification { get; set; }
	protected double atkInternal = 0.1, deltaTime = 0;
	protected bool attacking = true;
	protected Vector2 EndPoint;
	protected Node2D target;

	public override void _Ready()
	{
		SetParent();
		atk = (int)(parent.Stats.TotalAtk * Magnification);
		GetNode<Timer>("Timer").Start();
	}
	private void SetParent()
	{
		target = GetNode<Node2D>("../.."); //finger sprites
		parent = Player.Instance;

		GetParent().RemoveChild(this);
		if (parent is Node2D parent2D)
		{
			parent2D.AddChild(this);
		}

		LookAt(target.Position);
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
		QueueFree();
	}
}
