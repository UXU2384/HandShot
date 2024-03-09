using Godot;
using System;
using Battle;
public partial class Player
{
    private int level = 1, maxExp = 100, exp = 0;
    private double magnification = 1.05;
    private Ability BasicAbility = new(10, 0, 200);
    public Ability Ability { get; set; }
    public Stats Stats { get; set; }

    public SkillManager[] skills { get; private set; }

    [Signal]
    public delegate void PlayerDiedEventHandler();
    [Signal]
    public delegate void PlayerLevelUpEventHandler();
    public void SetSkill(int num, SkillManager skill)
    {
        skills[num] = skill;
    }
    private void Attack(double delta)
    {
        int index = 0;
        foreach (var skill in skills)
        {
            skill.Tick(delta);
            if (skill.Cooldown())
            {
                skill.Trigger(sprites[index]);
            }
            index++;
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
    private void LevelUp()
    {
        level++;

        maxExp = (int)(maxExp * magnification);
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