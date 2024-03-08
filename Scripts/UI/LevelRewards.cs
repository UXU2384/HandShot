using System;
using System.Text.RegularExpressions;
using Battle;
using Godot;

public partial class LevelRewards : Panel
{
	private readonly string[] skills = { "pulse_laser", "laser" };
	private SkillManager[] rewards;

	private Player player;
	private AICalculator calculator;

	private double confirmTime = 3, deltaTime = 0;
	
	public override void _Ready()
	{
		Hide();
		//ProcessMode = ProcessModeEnum.Disabled;
	}
	private void _on_player_level_up()
	{
		player = Player.Instance;
		calculator = AICalculator.Instance;
		rewards = new SkillManager[3];

		Random random = new();
		for (int i = 0; i < rewards.Length; i++)
		{
			int rng = random.Next(skills.Length);
			rewards[i] = new SkillManager(skills[rng], 2);
		}

		// ProcessMode = ProcessModeEnum.Inherit;
		Show();
	}
	public override void _Process(double delta)
	{
		string num = calculator.fingerPos;
		if (num is not null && num != "")
		{
			if (Regex.IsMatch(num, "^[1-3]$"))
			{
				deltaTime += delta;
				if (deltaTime >= confirmTime)
				{
					GD.Print("next door bro");
				}
			}
			else
			{
				deltaTime = 0;
			}
		}
	}
}
