using Godot;
using System;
using Battle;
using System.Collections.Generic;
public partial class HandSlime : Area2D
{
	private float radius = 100f;
	private double atkInternal = 0.4, deltaTime = 0;
	private AICalculator calculator;
	private CollisionShape2D[] collisions;

	private void _on_ai_initialized()
	{
		calculator = AICalculator.Instance;
	}
	public override void _Ready()
	{
		collisions = new CollisionShape2D[4];
		for (int i = 0; i < collisions.Length; i++)
		{
			collisions[i] = new CollisionShape2D
			{
				Shape = new ConvexPolygonShape2D()
			};
			AddChild(collisions[i]);
		}
	}
	public override void _PhysicsProcess(double delta)
	{
		deltaTime += delta;
		if (deltaTime >= atkInternal)
		{
			Attack();
			deltaTime = 0;
		}

		UpdatePolygonPositions(calculator.fingerPosition);
	}
	private void UpdatePolygonPositions(float[][] fingerPositions)
	{
		Vector2 rootFinger = new(fingerPositions[0][0], fingerPositions[0][1]);
		Vector2[] fingerDirection = new Vector2[5];
		for (int i = 1; i < 6; i++)
		{
			var fingerVector2 = new Vector2(fingerPositions[i * 4][0], fingerPositions[i * 4][1]) - rootFinger;
			fingerDirection[i - 1] = fingerVector2.Normalized() * radius;
		}

		int index = 0;
		foreach (var collision in collisions)
		{
			if (collision.Shape is ConvexPolygonShape2D convexPolygon)
			{
				convexPolygon.Points = new Vector2[] { new(0, 0), fingerDirection[index], fingerDirection[++index] };
			}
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
