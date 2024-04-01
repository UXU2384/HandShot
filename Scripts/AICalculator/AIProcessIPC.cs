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
        ProcessStartInfo startInfo = new()
        {
            // FileName = "python.exe",
            // Arguments = "Bin/AI/HandsAISocket.py",
            FileName = "Bin/AI/dist/HandsAI.exe",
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

            SocketConnect();

            instance = this;
            EmitSignal(SignalName.AIInitialized);
        }
        catch (Exception e)
        {
            GD.Print("嘗試啟動IPC失敗:" + e);
            QueueFree();
        }
    }
    private static void AIDisConnect()
    {
        foreach (Process killProcess in Process.GetProcesses().Where(p => p.ProcessName == "HandsAI"))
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
            fingerPos = DetectAndStorePos(fingerPosition);
            GD.Print(fingerPos);
        }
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
