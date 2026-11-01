using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class TCPClientScript : MonoBehaviour
{
    [SerializeField] public string hostName;
    [SerializeField] public uint port;

    public Action OnConnected;
    public Action OnDisconnected;
    public Action<string> OnMessageReceived;
    public bool Connected { 
        get 
        { 
            return socketConnection != null && socketConnection.Connected;
        } 
        private set { } 
    }

    private TcpClient socketConnection = null;
    private StreamReader reader;
    private StreamWriter writer;
    private CancellationTokenSource cancellation = null;
    private readonly ConcurrentQueue<string> pendingMessages = new ConcurrentQueue<string>();
    private readonly ConcurrentQueue<Action> mainThreadActions = new ConcurrentQueue<Action>();
    private float time;

    /// <summary>
    /// Starts a new TCP connection to the specified host and port.
    /// </summary>
    public void StartConnection()
    {
        if(socketConnection != null)
        {
            Debug.LogWarning("TCP connection is already established.");
            Disconnect();
            return;
        }
        if(cancellation != null && !cancellation.IsCancellationRequested)
        {
            Debug.LogWarning("TCP connection is already in progress.");
            Disconnect();
            return;
        }
        cancellation = new CancellationTokenSource();
        _ = ConnectAndReadAsync();
    }

    /// <summary>
    /// Sends a line of text to the TCP server.
    /// </summary>
    /// <param name="message">Message to send</param>
    public void SendLine(string message)
    {
        if (writer == null)
        {
            return;
        }

        try
        {
            writer.WriteLine(message);
            Debug.Log("Client sent message: " + message);
        }
        catch (IOException exception)
        {
            Debug.LogError("TCP send failed: " + exception.Message);
            Disconnect();
        }
        catch (ObjectDisposedException)
        {
            Debug.LogWarning("Cannot send because the TCP connection is closed.");
        }
    }


    private void Start()
    {
        //StartConnection();
    }

    /// <summary>
    /// Updates by processing any pending messages received from the server by passing them to the OnMessageReceived event.
    /// Additionally, every 10 seconds, a message is sent to the server. This method is called once per frame by Unity's game loop.
    /// </summary>
    private void Update()
    {
        while (pendingMessages.TryDequeue(out string message))
        {
            OnMessageReceived?.Invoke(message);
            Debug.Log("Server message received: " + message);
        }

        while (mainThreadActions.TryDequeue(out Action action))
        {
            action?.Invoke();
        }

        time += Time.deltaTime;
        if (time >= 10f)
        {
            SendLine("This is a message from one of your clients.");
            time = 0f;
        }
    }

    /// <summary>
    /// Begins an asynchronous operation to connect to the TCP server and read incoming messages.
    /// </summary>
    /// <returns></returns>
    private async Task ConnectAndReadAsync()
    {
        try
        {
            if (port > 65535)
            {
                Debug.LogError("TCP port must be between 0 and 65535.");
                return;
            }

            socketConnection = new TcpClient();
            await ConnectWithTimeoutAsync();

            NetworkStream stream = socketConnection.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, Encoding.UTF8)
            {
                AutoFlush = true
            };

            Debug.Log("Connected to " + hostName + ":" + port);
            mainThreadActions.Enqueue(OnConnected);

            while (!cancellation.IsCancellationRequested)
            {
                string line = await reader.ReadLineAsync();
                if (line == null)
                {
                    break;
                }

                pendingMessages.Enqueue(line);
            }
        }
        catch (TimeoutException exception)
        {
            ReportConnectionError(exception.Message);
        }
        catch (OperationCanceledException)
        {
            Debug.Log("TCP connection canceled.");
        }
        catch (Exception exception)
        {
            ReportConnectionError(exception.Message);
        }
        finally
        {
            Disconnect();
        }
    }

    /// <summary>
    /// Attempts to connect to the TCP server with a timeout of 5 seconds.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="OperationCanceledException">cancellation token is triggered</exception>
    /// <exception cref="TimeoutException">connection attempt timed out</exception>
    private async Task ConnectWithTimeoutAsync()
    {
        Task connectTask = socketConnection.ConnectAsync(hostName, (int)port);
        Task timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));
        Task cancellationTask = Task.Delay(Timeout.Infinite, cancellation.Token);
        Task completedTask = await Task.WhenAny(
            connectTask,
            timeoutTask,
            cancellationTask);

        if (completedTask == connectTask)
        {
            await connectTask;
            return;
        }

        Disconnect();

        if (cancellation.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellation.Token);
        }

        throw new TimeoutException("TCP connection attempt timed out after 5 seconds.");
    }

    /// <summary>
    /// Reports a connection error by logging the provided message.
    /// </summary>
    /// <param name="message"></param>
    private void ReportConnectionError(string message)
    {
        if (cancellation != null && !cancellation.IsCancellationRequested)
        {
            Debug.LogError("TCP connection failed: " + message);
        }
    }

    private void OnDestroy()
    {
        Disconnect();
    }

    /// <summary>
    /// Disconnects from the TCP server by calling close connetcion function and canceling token.
    /// </summary>
    public void Disconnect()
    {
        if (cancellation != null)
        {
            cancellation.Cancel();
        }

        CloseConnection();
    }

    /// <summary>
    /// Closes the TCP connection and disposes of the reader and writer streams.
    /// </summary>
    private void CloseConnection()
    {
        if (reader != null)
        {
            reader.Dispose();
            reader = null;
        }

        if (writer != null)
        {
            writer.Dispose();
            writer = null;
        }

        if (socketConnection != null)
        {
            socketConnection.Close();
            socketConnection = null;
        }
        mainThreadActions.Enqueue(OnDisconnected);
    }
}
