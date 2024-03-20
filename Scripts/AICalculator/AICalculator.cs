using Godot;
using System;

public partial class AICalculator : Node
{
    const int fingerBendThresholdAngle = 60;
    private static string DetectAndStorePos(float[][] hand)
    {
        int[] v1, v2;
        int[] angleList = new int[5];
        for (int i = 1; i <= 5; i++)
        {
            int fingerKeyPoint = i * 4;
            v1 = CalculateVector(hand[0], hand[fingerKeyPoint - 2]);
            v2 = CalculateVector(hand[fingerKeyPoint - 1], hand[fingerKeyPoint]);

            angleList[i - 1] = Vector2DAngle(v1, v2);
        }

        int conditionMask = 0;
        // 使用位運算表示條件的組合
        conditionMask |= (angleList[0] >= fingerBendThresholdAngle) ? 1 << 4 : 0;
        conditionMask |= (angleList[1] >= fingerBendThresholdAngle) ? 1 << 3 : 0;
        conditionMask |= (angleList[2] >= fingerBendThresholdAngle) ? 1 << 2 : 0;
        conditionMask |= (angleList[3] >= fingerBendThresholdAngle) ? 1 << 1 : 0;
        conditionMask |= (angleList[4] >= fingerBendThresholdAngle) ? 1 << 0 : 0;

        return CheckConditions(conditionMask);
    }
    private static int[] CalculateVector(float[] point1, float[] point2)
    {
        return new int[] { (int)point1[0] - (int)point2[0], (int)point1[1] - (int)point2[1] };
    }
    private static int Vector2DAngle(int[] v1, int[] v2)
    {
        double dotProduct = v1[0] * v2[0] + v1[1] * v2[1];
        double magnitudeV1 = Math.Sqrt(v1[0] * v1[0] + v1[1] * v1[1]);
        double magnitudeV2 = Math.Sqrt(v2[0] * v2[0] + v2[1] * v2[1]);

        // 避免變成0
        if (magnitudeV1 == 0 || magnitudeV2 == 0)
        {
            return 180;
        }

        double cosTheta = dotProduct / (magnitudeV1 * magnitudeV2);
        double angleRad = Math.Acos(cosTheta);
        int angleDeg = (int)(angleRad * 180 / Math.PI);

        return angleDeg;
    }
    private static string CheckConditions(int conditionMask)
    {
        return conditionMask switch
        {   // 0 = 伸直, 1 = 彎曲
            0b11111 => "0",
            0b10111 => "1",
            0b10011 => "2",
            0b10001 => "3",
            0b10000 => "4",
            0b00000 => "5",
            0b01110 => "6",
            0b00111 => "7",
            0b00011 => "8",
            0b00001 => "9",
            _ => ""    // default
        };
    }
}