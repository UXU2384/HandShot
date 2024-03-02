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
    public double AtkInternal = 1;
    public float Speed = 50;
    public Ability Ability { get; protected set; }
    public Stats Stats { get; set; }
    public delegate int DiedEventHandler();

    protected AnimatedSprite2D sprite;
    protected Player player;
    protected double deltaTime = 0;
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
    protected void Died()
    {
        SetCollisionLayerValue(1, false);

        Tween tween = CreateTween();
        tween.TweenProperty(sprite, "modulate:a", 0, 1.2f);
        tween.TweenCallback(Callable.From(QueueFree));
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
}