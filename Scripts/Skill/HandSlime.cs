using Godot;
using System;
using Battle;
using System.Collections.Generic;
public partial class HandSlime : Area2D
{
	private float radius = 100f;
	private double atkInternal = 0.4, deltaTime = 0;

	public override void _PhysicsProcess(double delta)
	{
		deltaTime += delta;
		if (deltaTime >= atkInternal)
		{
			Attack();
			deltaTime = 0;
		}
	}

	private void Attack()
	{
		HashSet<IDamageable> uniqueObjects = new();
		foreach (Node2D body in GetOverlappingBodies())
		{
			if (body is IDamageable target && uniqueObjects.Add(target))
			{
				target.TakeDamage(10);
			}
		}
	}

}
