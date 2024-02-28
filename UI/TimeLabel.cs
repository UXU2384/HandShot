using Godot;
using System;

public partial class TimeLabel : Label
{
	private float seconds;
	private int hour, minute;
	private void _on_timer_timeout()
	{
		seconds += 0.1f;
		minute += (int)seconds / 60;
		hour += minute / 60;

		seconds %= 60;
		minute %= 60;

		Text = $"{hour:00}:{minute:00}:{seconds:00.0}"; // 確保有兩位數, 且seconds小數點後只有一位
	}
}
