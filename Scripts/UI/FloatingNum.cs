using Godot;
using System;

public partial class FloatingNum : Label
{
	public void SetText(int value)
	{
		Text = value.ToString();
	}
	public override void _Ready()
	{
		Tween tween = CreateTween();
		tween.TweenProperty(this, "position:y", -90, 1f);
		tween.TweenProperty(this, "modulate:a", 0, 1f);
		tween.TweenCallback(Callable.From(QueueFree));
	}
}
