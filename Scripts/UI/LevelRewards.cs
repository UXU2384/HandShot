using System;
using System.Text.RegularExpressions;
using Battle;
using Godot;

internal enum RewardProcess
{
	SelectReward,
	SelectFinger
}
public partial class LevelRewards : Panel
{
	private readonly string[] skills = { "pulse_laser", "laser" };
	private SkillManager[] rewards;
	private SkillManager reward;

	[Export]
	public ColorRect[] optionRect;
	private Color defaultColor = new(0.145f, 0.145f, 0.145f, 0.761f);

	[Export]
	public Label label;
	private Color white = new(1, 1, 1);

	private Player player;
	private AICalculator calculator;

	private RewardProcess process;
	private double confirmTime = 3, deltaTime = 0;
	private int handNum;
	private void _on_player_level_up()
	{
		player = Player.Instance;
		calculator = AICalculator.Instance;

		rewards = new SkillManager[3];

		process = RewardProcess.SelectReward;

		Random random = new();
		for (int i = 0; i < rewards.Length; i++)
		{
			int rng = random.Next(skills.Length);
			rewards[i] = new SkillManager(skills[rng], 1);

			var optionLabel = GetNode<Label>($"HBoxContainer/Option{i + 1}/Label");
			optionLabel.Text = $"{skills[rng]}\n{skills[rng]}";
		}

		ProcessMode = ProcessModeEnum.WhenPaused;
		Show();
	}
	public override void _Process(double delta)
	{
		var fingerPos = calculator.fingerPos;
		if (fingerPos is not null && fingerPos != "")
		{
			HandNumEqualFingerPos(fingerPos.ToInt() - 1);
		}

		deltaTime += delta;

		switch (process)
		{
			case RewardProcess.SelectReward:
				label.Hide();
				GetNode<Control>("HBoxContainer").Show();

				SelectReward();
				break;
			case RewardProcess.SelectFinger:
				GetNode<Control>("HBoxContainer").Hide();
				label.Show();

				SelectFinger();
				break;
			default:
				break;
		}
	}
	private bool HandNumEqualFingerPos(int fingerPos)
	{
		if (handNum != fingerPos)
		{
			if (handNum >= 0 && handNum < rewards.Length)
			{
				optionRect[handNum].Color = defaultColor;
				label.LabelSettings.FontColor = white;
			}

			handNum = fingerPos;
			deltaTime = 0;
		}
		return true;
	}
	private void SelectReward()
	{
		if (handNum >= 0 && handNum < rewards.Length)
		{
			var originalColor = optionRect[handNum].Color;
			originalColor.G = (float)(deltaTime / confirmTime);

			optionRect[handNum].Color = originalColor;

			if (deltaTime >= confirmTime)
			{
				reward = rewards[handNum];

				deltaTime = 0;
				process = RewardProcess.SelectFinger;
			}
		}
	}
	private void SelectFinger()
	{
		if (handNum >= 0 && handNum <= 4)
		{
			var colorValue = (float)(1 - deltaTime / confirmTime);
			label.LabelSettings.FontColor = new Color(colorValue, 1f, colorValue);
			label.Text = $"選擇替換的技能槽位:\n{handNum + 1}";

			if (deltaTime >= confirmTime)
			{
				player.SetSkill(handNum, reward);

				deltaTime = 0;
				process = RewardProcess.SelectReward;

				ProcessMode = ProcessModeEnum.Disabled;
				Hide();
				GetTree().Paused = false;
			}
		}
	}
}
