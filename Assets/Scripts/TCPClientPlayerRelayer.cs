using System;
using System.Collections.Generic;
using UnityEngine;

public class TCPClientPlayerRelayer : MonoBehaviour
{
    [SerializeField] TCPClientScript tcpClient;
    [SerializeField] AdvancedPlayer player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(player == null) 
            player = FindAnyObjectByType<AdvancedPlayer>().GetComponent<AdvancedPlayer>();
        if (player == null)
        {
            Debug.LogError("Player not found");
            return;
        }
        player.LiveInput();

        if (tcpClient == null)
            tcpClient = FindAnyObjectByType<TCPClientScript>().GetComponent<TCPClientScript>();
        if (tcpClient == null)
        {
            Debug.LogError("TCP Client not found");
            return;
        }
        tcpClient.OnMessageReceived += DataReciver;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DataReciver(string message)
    {
        try
        {
            if (message.Contains("jointValues"))
            {
                var values = JsonUtility.FromJson<TCPJointMessage>(message);
                player.AddData(values.jointValues);
                Debug.Log("Data line recived via TCP");
            }
            else if (message.Contains("jointNames"))
            {
                var values = JsonUtility.FromJson<TCPJointNameMessage>(message);
                player.AddHeader(values.jointNames);
                Debug.Log("Header recived via TCP");
            }
        }
        catch(Exception e) {
            Debug.LogWarning("Test server got exception: "+e);
        }
    }
}


[Serializable]
public struct TCPJointMessage
{
    public float[] jointValues;
}

[Serializable]
public struct TCPJointNameMessage
{
    public string[] jointNames;
}
