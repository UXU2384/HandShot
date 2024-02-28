using Godot;
using System;

public partial class TimeLabel : Label
{
	private float time;
	private void _on_timer_timeout()
	{
		time += 0.1f;
		Text = time.ToString("0.0");
	}
}
