using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class TestTCPServer : MonoBehaviour
{
    private TcpListener tcpListener;
    private Thread tcpListenerThread;
    private TcpClient connectedTcpClient;
    private float time = 0;

    private bool connected = false;
    [SerializeField] private TextAsset csvFile;
    public TCPJointNameMessage headerLine;
    public List<TCPJointMessage> valueLines;
    [SerializeField] private int playbackSimulateIndex = 0;
    private bool headerSent = false;

    [SerializeField][Range(0.1F,100.0F)] float speed = 1.0F;

    void Start()
    {
        tcpListenerThread = new Thread(new ThreadStart(ListenForIncomingRequests));
        tcpListenerThread.IsBackground = true;
        tcpListenerThread.Start();

        ReadIn();
    }
    void Update()
    {
        time += Time.deltaTime;
        if (time*speed > 1)
        {
            //SendMessage();
            time-= 1/speed;
            if (connected)
            {
                if(!headerSent)
                {
                    var message = JsonUtility.ToJson(headerLine);
                    SendTCPMessage(message);
                    headerSent = true;
                }
                else
                {
                    var message = JsonUtility.ToJson(valueLines[playbackSimulateIndex]);
                    SendTCPMessage(message);
                    playbackSimulateIndex++;
                    if (playbackSimulateIndex >= valueLines.Count)
                        playbackSimulateIndex = 0;
                }
            }
        }
    }
    void OnDestroy()
    {
        tcpListenerThread.Abort();
    }

    private void ListenForIncomingRequests()
    {
        try
        {
            tcpListener = new TcpListener(IPAddress.Parse("127.0.0.1"), 8052);
            tcpListener.Start();
            Debug.Log("Server is listening");

            while (true)
            {
                using (connectedTcpClient = tcpListener.AcceptTcpClient())
                {
                    using (NetworkStream stream = connectedTcpClient.GetStream())
                    {
                        byte[] bytes = new byte[1024];
                        int length;
                        while ((length = stream.Read(bytes, 0, bytes.Length)) != 0)
                        {
                            var incomingData = new byte[length];
                            Array.Copy(bytes, 0, incomingData, 0, length);
                            string clientMessage = Encoding.ASCII.GetString(incomingData);
                            Debug.Log("Client message received: " + clientMessage);
                            connected = true;
                        }
                    }
                }
            }
        }
        catch (SocketException socketException)
        {
            Debug.Log("SocketException: " + socketException.ToString());
        }
    }

    private void SendTCPMessage(string message)
    {
        if (connectedTcpClient == null)
        {
            return;
        }

        try
        {
            NetworkStream stream = connectedTcpClient.GetStream();
            if (stream.CanWrite)
            {
                //string serverMessage = "This is a message from your server.";
                string serverMessage = message;
                byte[] serverMessageAsByteArray = Encoding.UTF8.GetBytes(serverMessage + "\n");
                stream.Write(serverMessageAsByteArray, 0, serverMessageAsByteArray.Length);
                Debug.Log("Server sent message: " + serverMessage);
                //stream.Write(serverMessageAsByteArray, 0, serverMessageAsByteArray.Length);
                //Debug.Log("Server sent message: " + serverMessage);
            }
        }
        catch (SocketException socketException)
        {
            Debug.Log("SocketException: " + socketException.ToString());
        }
    }
    public void ReadIn()
    {
        string[] lines = csvFile.text.Split("\n")
            .Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
        string[] header = lines[0].Split(",");
        headerLine = new();
        headerLine.jointNames = header;
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Split(",");
            float[] floatLine = new float[line.Length];

            for (int j = 0; j < line.Length; j++)
            {
                floatLine[j] = float.Parse(line[j],
                    CultureInfo.InvariantCulture.NumberFormat);
            }

            TCPJointMessage tcpJoinDatas = new();
            tcpJoinDatas.jointValues = floatLine;
            valueLines.Add(tcpJoinDatas);
        }
    }
}
