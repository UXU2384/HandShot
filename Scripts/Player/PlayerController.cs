using Godot;
using System;
using Battle;

partial class Player
{
    private AICalculator calculator;
    private Vector2 windowSize, halfWindowSize, scaledWindowSize;
    private const float toleranceDistance = 10f;
    private void _on_ai_initialized()
    {
        calculator = AICalculator.Instance;
    }
    private void GetGameWindowSize()
    {
        windowSize = DisplayServer.WindowGetSize();
        scaledWindowSize = windowSize / new Vector2(300, 250);
        halfWindowSize = windowSize / 2;
    }
	private void CreateFingerSprite()
	{
		sprites = new Sprite2D[5];
		for (int i = 0; i < sprites.Length; i++)
		{
			sprites[i] = new Sprite2D
			{
				Texture = new CanvasTexture(),
				Scale = new Vector2(20, 20)
			};
			AddChild(sprites[i]);
		}
	}
    private void UpdateFingerPositions(float[][] fingerPositions)
    {
        int index = 1;
        foreach (var sprite in sprites)
        {
            var fingerVector2 = new Vector2(fingerPositions[index * 4][0], fingerPositions[index * 4][1]) * scaledWindowSize - halfWindowSize;
            if (sprite.Position.DistanceTo(fingerVector2) > toleranceDistance)
            {
                sprite.Position = fingerVector2;
                // sprite.LookAt(sprite.Position * 2);
            }
            index++;
        }
    }
}