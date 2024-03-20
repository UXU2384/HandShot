using Godot;
using System;
public partial class CameraView : Sprite2D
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
		
        Texture = ImageTexture.CreateFromImage(calculator.cameraView);
	}
}