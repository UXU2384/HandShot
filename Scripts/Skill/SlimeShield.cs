using Godot;
using Battle;
using System;
using System.Collections.Generic;
public partial class SlimeShield : CharacterBody2D, IDamageable, ISkill
{
    public string SkillName { get; private set; } = "史萊姆防護罩";
    public string SkillDescription { get; private set; }
    public int Level { get; set; } = 1;

    public Ability Ability { get; set; }
    public Stats Stats { get; set; }


    double basicMagnification = 0.2, magnification;
    double cd = 1.2, tick = 0;
    Player player;
    Node2D[] targets = new Node2D[2];

    private float radius = 100f;
    private double atkInternal = 0.4, deltaTime = 0;

    public override void _Ready()
    {
        magnification = basicMagnification * Level;

        player = Player.Instance;
        int hp = player.Ability.Hp * (int)magnification;

        SkillDescription = $"展開可承受{hp}點傷害的史萊姆防護罩，每隔{cd}秒修補。";
    }
    public void Selected(int fingerNum)
    {
        Ability = new(0, 0, player.Ability.Hp * (int)magnification);
        Stats = new(Ability);

        targets[0] = player.sprites[fingerNum];
        if (fingerNum > 3)
        {
            targets[1] = player.sprites[1];
        }
        else
        {
            targets[1] = player.sprites[++fingerNum];
        }

        player.AddChild(this);
    }
    public override void _PhysicsProcess(double delta)
    {
        var polygon = GetNode<Polygon2D>("Polygon2D");
        var collisionPolygon = GetNode<CollisionPolygon2D>("CollisionPolygon2D");

        Vector2[] vertices = new Vector2[] {
            Position,
            Position.DirectionTo(new Vector2(100,200)) * radius,
            Position.DirectionTo(new Vector2(-100,200)) * radius
        };

        polygon.Polygon = vertices;
        collisionPolygon.Set("Polygon", vertices);
    }
    public void TakeDamage(int damage)
    {
        Stats.LossHp(this, damage);
        if (Stats.CurrentHp <= 0)
        {
            Hide();
        }
    }

}