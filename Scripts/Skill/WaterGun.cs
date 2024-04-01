using Battle;
using Godot;

public partial class WaterGun : Node, ISkill
{
    public string SkillName { get; private set; } = "水槍";
    public string SkillDescription { get; private set; }
    public int Level { get; set; } = 1;

    double basicMagnification = 1.2, magnification;
    double cd = 1.2, tick = 0;
    Player player;

    [Export]
    public PackedScene bulletScene;
    BulletManager bullet;

    public override void _Ready()
    {
        magnification = basicMagnification * Level;

        player = Player.Instance;
        int atk = player.Ability.Atk * (int)magnification;

        bullet = new(bulletScene);

        GetNode<Timer>("Timer").WaitTime = cd;
        SkillDescription = $"每隔{cd}秒發射一次水柱，造成{atk}點傷害。";
    }
    public void Selected(int fingerNum)
    {
        GetParent().RemoveChild(this);
        player.sprites[fingerNum].AddChild(this);
    }
    private void _on_timer_timeout()
    {
        bullet.Trigger(this, magnification);
    }
}