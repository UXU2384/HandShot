using Godot;
using System;
public partial class VirtualHand : Line2D
{
	private AICalculator calculator;
	private void _on_ai_initialized()
	{
		calculator = AICalculator.Instance;
	}
	public override void _Process(double delta)
	{
		if (calculator == null)
		{
			GD.Print("AICalculator is null. Wait for calculator.");
			GetTree().Paused = true;
			return;
		}
		UpdateLinePositions(calculator.fingerPosition);
	}
	private void UpdateLinePositions(float[][] fingerPositions)
	{
		int index = 0;
		foreach (float[] pos in fingerPositions)
		{
			SetPointPosition(index++, new Vector2(pos[0], pos[1]));
		}
	}
}
