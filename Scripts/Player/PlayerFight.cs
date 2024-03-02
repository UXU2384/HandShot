public partial class Player
{
    private void TriggerSkill()
    {
        int index = 0;
        foreach (var skill in skills)
        {
            skill.Trigger(sprites[index]);
        }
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
    public void TakeDamage(int damage)
    {
        damage -= Stats.TotalDef;
        Stats.LossHp(this, damage);
        if (Stats.CurrentHp <= 0)
        {
            EmitSignal(SignalName.Died);
            QueueFree();
            GetTree().Paused = true;
        }
    }
}