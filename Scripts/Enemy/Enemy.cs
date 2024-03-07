using Godot;
using System;
using Battle;

public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    Attacking,
    Died
}
public partial class Enemy : CharacterBody2D, IDamageable
{
    public EnemyState enemyState = EnemyState.Chase;
    public float Speed = 50;
    protected Player player;
    protected AnimatedSprite2D sprite;

    public override void _Ready()
    {
        player = Player.Instance;
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        SetAbility();
    }
    public override void _PhysicsProcess(double delta)
    {
        switch (enemyState)
        {
            case EnemyState.Chase:
                Chase();
                deltaTime += delta;
                if (deltaTime > atkInternal)
                {
                    Attack();
                }
                break;
            case EnemyState.Died:
                Die();
                break;
            default:
                enemyState = EnemyState.Idle;
                break;
        }
    }
    protected virtual void Chase()
    {
        sprite.Play();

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
        Velocity = direction * Speed;
        MoveAndSlide();
    }
}