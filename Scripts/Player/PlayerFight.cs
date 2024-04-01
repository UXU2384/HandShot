using Godot;
using Battle;
public partial class Player
{
    int level = 1, maxExp = 100, exp = 0, increasedExp = 100;
    readonly Ability BasicAbility = new(10, 0, 200);
    public Ability Ability { get; private set; }
    public Stats Stats { get; set; }

    public string[] Skills { get; private set; }

    [Signal]
    public delegate void PlayerDiedEventHandler();
    [Signal]
    public delegate void PlayerLevelUpEventHandler();
    public void SetSkill(int num, Node skillNode)
    {
        if (skillNode is ISkill skill)
        {
            Skills[num] = skill.SkillName;
            sprites[num].AddChild(skillNode);
        }
        else
        {
            GD.Print("Is not skill");
        }
    }
    public void KillEnemy(int enemyExp)
    {
        exp += enemyExp;
        while (exp >= maxExp)
        {
            exp -= maxExp;
            LevelUp();
        }
    }
    void LevelUp()
    {
        level++;
        maxExp = increasedExp * level;

        EmitSignal(SignalName.PlayerLevelUp);
        GetTree().Paused = true;
    }
    public void TakeDamage(int damage)
    {
        damage -= Stats.TotalDef;
        Stats.LossHp(this, damage);
        if (Stats.CurrentHp <= 0)
        {
            EmitSignal(SignalName.PlayerDied);
            QueueFree();
            GetTree().Paused = true;
        }
    }
}