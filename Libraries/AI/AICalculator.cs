using Godot;
using System;
using System.Diagnostics;
using System.Linq;
public partial class AICalculator : Node
{
    [Signal]
    public delegate void AIInitializedEventHandler();
    private static AICalculator instance;
    public float[][] fingerPosition;
    public string fingerPos;
    public static AICalculator Instance
    {
        get { return instance; }
    }
    public override void _Ready()
    {
        if (instance == null)
        {
            fingerPosition = new float[21][];
            for (int i = 0; i < fingerPosition.Length; i++)
            {
                fingerPosition[i] = new float[2];
            }

            AIStartConnect();
        }
        else
        {
            QueueFree(); // 如果不是唯一實例，則銷毀該節點
        }
    }
    private void AIStartConnect()
    {
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            //FileName = "python.exe",
            //Arguments = "Libraries/AI/FPHandsAI.py",
            FileName = "Libraries/AI/dist/FPHandsAI.exe",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardInput = true,
            CreateNoWindow = true
        };

        Process process = new()
        {
            StartInfo = startInfo
        };
        process.OutputDataReceived += new DataReceivedEventHandler(OutputHandler);

        try
        {
            process.Start();
            process.BeginOutputReadLine();

            instance = this;
            EmitSignal(SignalName.AIInitialized);
        }
        catch (Exception e)
        {
            GD.Print("AI_Connection process error :" + e);
            QueueFree();
        }
    }
    private static void AIDisConnect()
    {
        foreach (Process killProcess in Process.GetProcesses().Where(p => p.ProcessName == "FPHandsAI"))
        {
            killProcess.Kill();
        }
    }
    private void OutputHandler(object sender, DataReceivedEventArgs args)
    {
        if (args.Data is not null)
        {
            string[] dataArray = Json.ParseString(args.Data).AsStringArray();
            for (int i = 0; i < dataArray.Length; i++)
            {
                fingerPosition[i] = Json.ParseString(dataArray[i]).AsFloat32Array();
            }
            // fingerPos = DetectAndStorePos(fingerPosition);
        }
    }
    private string CheckConditions(int conditionMask)
    {
        switch (conditionMask)
        {   // 0 = 伸直, 1 = 彎曲
            case 0b11111: return "0";
            case 0b10111: return "1";
            case 0b10011: return "2";
            case 0b10001: return "3";
            case 0b10000: return "4";
            case 0b00000: return "5";
            case 0b01110: return "6";
            case 0b00111: return "7";
            case 0b00011: return "8";
            case 0b00001: return "9";
            default: return "";
        }
    }
    private string DetectAndStorePos(float[][] hand)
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
        conditionMask |= (angleList[0] >= 60) ? 1 << 4 : 0;
        conditionMask |= (angleList[1] >= 60) ? 1 << 3 : 0;
        conditionMask |= (angleList[2] >= 60) ? 1 << 2 : 0;
        conditionMask |= (angleList[3] >= 60) ? 1 << 1 : 0;
        conditionMask |= (angleList[4] >= 60) ? 1 << 0 : 0;

        return CheckConditions(conditionMask);
    }
    private int[] CalculateVector(float[] point1, float[] point2)
    {
        return new int[] { (int)point1[0] - (int)point2[0], (int)point1[1] - (int)point2[1] };
    }
    // 根據兩點的座標，計算角度
    private int Vector2DAngle(int[] v1, int[] v2)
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
    private void _on_pause_pressed()
    {
        AIDisConnect();
    }
    public override void _ExitTree()
    {
        AIDisConnect();
    }
}
