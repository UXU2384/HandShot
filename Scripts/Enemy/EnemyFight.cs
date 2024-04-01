using Godot;
using System;
using Battle;

public partial class Enemy : CharacterBody2D, IDamageable
{
    public int Level { get; set; } = 1;
    protected double magnification = 1.1; // 升級增長倍率
    protected int exp = 0;

    protected Ability BasicAbility;
    public Ability Ability { get; protected set; }
    public Stats Stats { get; set; }

    public double atkInternal = 1;
    protected double deltaTime = 0;

    public delegate void EnemyDiedEventHandler(int exp);
    public event EnemyDiedEventHandler OnEnemyDied;
    public virtual void SetAbility()
    {
        double increasedValue = magnification * Level;
        exp *= (int)increasedValue;
        Ability = new Ability(BasicAbility, increasedValue);
        Stats = new Stats(Ability);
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
    public virtual void TakeDamage(int damage)
    {
        damage -= Stats.TotalDef;
        Stats.LossHp(this, damage);
        if (Stats.CurrentHp <= 0)
        {
            enemyState = EnemyState.Died;
        }
    }
    protected virtual void Die()
    {
        OnEnemyDied?.Invoke(exp);
        SetCollisionLayerValue(1, false);

        Tween tween = CreateTween();
        tween.TweenProperty(sprite, "modulate:a", 0, 1.2f);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}