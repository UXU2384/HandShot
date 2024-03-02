using Godot;
using System;
using Battle;
public partial class Slime : Enemy
{
	public override void _PhysicsProcess(double delta)
	{
		switch (enemyState)
		{
			case EnemyState.Chase:
				Chase();
				if (deltaTime > AtkInternal)
				{
					Attack();
				}
				break;
			case EnemyState.Died:
				Died();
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
}
