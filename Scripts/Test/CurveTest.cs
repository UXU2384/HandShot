using Godot;
using System;

public partial class CurveTest : Node2D
{
    private Line2D line;
    public override void _Ready()
    {
        line = new Line2D
        {
            DefaultColor = new Color(1, 1, 1),
            Width = 0.1f
        };
        AddChild(line);

        Function3();
    }
    private void Function1()
    {
        for (float theta = 0; theta <= 360; theta += 0.1f)
        {
            float x = 8 * Mathf.Cos(theta) - 6 * Mathf.Cos(8 * theta / 3);
            float y = 8 * Mathf.Sin(theta) - 6 * Mathf.Sin(8 * theta / 3);

            line.AddPoint(new Vector2(x, y) * 5);
        }
    }
    private void Function2()
    {
        for (float theta = 0; theta <= 360; theta += 0.1f)
        {
            float r = 20 * (Mathf.Tan(17 * theta) + 1 / Mathf.Tan(17 * theta));
            float x = r * Mathf.Cos(theta);
            float y = r * Mathf.Sin(theta);

            line.AddPoint(new Vector2(x, y) * 20);
        }
    }
    private void Function3()
    {
    }
}
