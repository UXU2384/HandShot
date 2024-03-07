using Battle;
using Godot;
using System;

public partial class PlayerHealthBar : ProgressBar
{
	private Stats stats;
	private Label label;

	public override void _Ready()
	{
		stats = Player.Instance.Stats;
		MaxValue = stats.TotalHp;
		Value = stats.CurrentHp;

		label = GetNode<Label>("Label");
		label.Text = $"{Value} / {MaxValue}";
	}
	public override void _Process(double delta)
	{
		MaxValue = stats.TotalHp;
		Value = stats.CurrentHp;
		
		label.Text = $"{Value} / {MaxValue}";
	}
}
