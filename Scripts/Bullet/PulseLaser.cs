using Godot;
using Battle;
public partial class PulseLaser : Laser
{
    public override void _PhysicsProcess(double delta)
    {
        base.HandleCollisionAndEffects();
    }
    private void _on_timer_timeout()
	{
		attacking = false;

		Tween tween = CreateTween();
		tween.TweenProperty(this, "scale:y", 0, 1f);
		tween.TweenCallback(Callable.From(QueueFree));
	}
}
