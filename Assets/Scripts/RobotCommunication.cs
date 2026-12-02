using UnityEngine;
using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

[Serializable]
public class PoseJson
{
    public float[] position;
    public float[] quaternion;
}

[Serializable]
public class JsonMessage
{
    public PoseJson left_wrist_pose;
    public PoseJson right_wrist_pose;
}

public class RobotCommunication : MonoBehaviour
{
    private ClientWebSocket ws;
    private CancellationTokenSource cts;

    [SerializeField]
    private string serverUrl = "ws://192.168.0.102:8000/ws";
    [SerializeField]
    private string serverPort = "8000";
    [SerializeField]
    private string serverIP = "192.168.0.102";

    async void Start()
    {
        await Connect();
    }

    async Task Connect()
    {
        serverUrl = $"ws://{serverIP}:{serverPort}/ws";
        ws = new ClientWebSocket();
        cts = new CancellationTokenSource();
        Debug.Log("Connecting to FastAPI at: " + serverUrl);
        try
        {
            await ws.ConnectAsync(
                new Uri(serverUrl),
                cts.Token
            );

            Debug.Log("Connected to FastAPI!");

            _ = ReceiveLoop();
        }
        catch (Exception e)
        {
            Debug.LogError("WebSocket connection failed: " + e.Message);
        }

        await SendMessage(new PoseJson(), new PoseJson());
    }

    async Task ReceiveLoop()
    {
        byte[] buffer = new byte[4096];

        try
        {
            while (ws.State == WebSocketState.Open)
            {
                var result = await ws.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    cts.Token
                );

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                string message = Encoding.UTF8.GetString(
                    buffer, 0, result.Count
                );

                Debug.Log("Received: " + message);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Receive error: " + e.Message);
        }
    }

    public async Task SendMessage(PoseJson leftPose, PoseJson rightPose)
    {
        if (ws == null || ws.State != WebSocketState.Open)
            return;
        Debug.Log("Sending message to FastAPI...");
        leftPose.position = new float[]
        {
            0.241275f,
            0.151653f,
            0.888231f 
        };

        leftPose.quaternion = new float[]
        {
            0.0000293f,
            0.0000275f,
            -0.0000958f,
            1.0f
        };

        rightPose.position = new float[]
        {
            0.241275f,
            -0.151643f,
            0.888231f
        };
        rightPose.quaternion = new float[]
        {
            -0.0000293f,
            0.0000275f,
            0.0000958f,
            1.0f
        };

        string json = JsonUtility.ToJson(new JsonMessage() { left_wrist_pose = leftPose, right_wrist_pose=rightPose});

        byte[] bytes = Encoding.UTF8.GetBytes(json);

        await ws.SendAsync(
            new ArraySegment<byte>(bytes),
            WebSocketMessageType.Text,
            true,
            cts.Token
        );
    }

    async void OnDestroy()
    {
        if (cts != null)
        {
            cts.Cancel();

            if (ws != null && ws.State == WebSocketState.Open)
            {
                try
                {
                    await ws.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Client closing",
                        CancellationToken.None
                    );
                }
                catch { }
            }

            ws?.Dispose();
            cts.Dispose();
        }
    }
}

