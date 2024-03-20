using Godot;
using System;
using System.Net.Sockets;
using System.Net;
using System.Threading;

public partial class AICalculator : Node
{
    public Image cameraView = new();
    private readonly TcpListener listener = new(IPAddress.Parse("127.0.0.1"), 18311);
    private NetworkStream stream;
    private void SocketConnect()
    {
        listener.Start();
        GD.Print("Server started. Waiting for connections...");

        TcpClient client = listener.AcceptTcpClient();
        GD.Print("Client connected.");

        stream = client.GetStream();

        Thread clientThread = new(SocketCommunicationThread);
        clientThread.Start();
    }

    private void SocketCommunicationThread()
    {
        while (true)
        {
            ReceiveImages();
        }
    }
    private void ReceiveImages()
    {
        byte[] sizeBuffer = CreateBufferFromStream(4);  // uint是32位元 = 4個bytes
        uint imgSize = BitConverter.ToUInt32(sizeBuffer, 0);

        byte[] imageBuffer = CreateBufferFromStream((int)imgSize);
        cameraView.LoadPngFromBuffer(imageBuffer);
    }
    private byte[] CreateBufferFromStream(int bufferSize)
    {
        byte[] buffer = new byte[bufferSize];
        int byteRead = 0;
        while (byteRead < buffer.Length)
        {
            byteRead += stream.Read(buffer, byteRead, bufferSize - byteRead);
        }
        return buffer;
    }
}

