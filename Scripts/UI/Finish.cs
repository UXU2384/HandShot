using Godot;
using System;

public partial class Finish : ColorRect
{
	public void Settlement(int hour, int minute, float seconds, int score)
	{
		var messageLabel = GetNode<Label>("Message");
		
		string timeMessage = $"生存時間:\n{hour:0}小時\n{minute:00}分 {seconds:00.0}秒";
		string scoreMessage = $"最終分數為{score}!";

		messageLabel.Text = $"被擊敗了...\n{timeMessage}\n{scoreMessage}";
		GetTree().Paused = true;
		Show();
	}
}
