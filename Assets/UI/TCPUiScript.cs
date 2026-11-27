using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TCPUiScript : MonoBehaviour
{
    [SerializeField] TCPClientScript tCPClient;
    [SerializeField] Button connectButton;
    [SerializeField] TMP_InputField ipInputField;
    [SerializeField] TMP_InputField portInputField;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTcpClientScript();
    }
    private void SetTcpClientScript()
    {
        if (tCPClient == null)
        {
            Debug.LogError("TCP client not bind to UI");
            return;
        }

        if (connectButton != null)
        {
            connectButton.onClick.RemoveAllListeners();
            connectButton.onClick.AddListener(ConnectionButtonPressed);
            if (!tCPClient.Connected)
            {
                connectButton.GetComponentInChildren<TMP_Text>().text = "Connect";
                connectButton.GetComponent<Image>().color = Color.softRed;
            }
        }
        else
        {
            Debug.LogWarning("TCP Connect button not set");
        }

        if (ipInputField != null)
        {

        }
        else
        {
            Debug.LogWarning("TCP IP input field not set");
        }

        if (portInputField != null)
        {
            portInputField.characterLimit = 5;
            portInputField.onValidateInput += PortValidate;
        }
        else
        {
            Debug.LogWarning("TCP Port input field not set");
        }

        tCPClient.OnDisconnected += Disconnected;
        tCPClient.OnConnected += Connected;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void ConnectionButtonPressed()
    {
        if (!tCPClient.Connected)
        {
            Connect();
        }
        else
        {
            Disconnect();
        }
    }
    private void Connect()
    {
        connectButton.enabled = false;
        ipInputField.enabled = false;
        portInputField.enabled = false;
        connectButton.GetComponentInChildren<TMP_Text>().text = "Connecting...";
        connectButton.GetComponent<Image>().color = Color.white;

        if (string.IsNullOrEmpty(ipInputField.text))
            ipInputField.text = "localhost";
        tCPClient.hostName=ipInputField.text;
        if (string.IsNullOrEmpty(portInputField.text))
            portInputField.text = "8052";
        tCPClient.port = uint.Parse(portInputField.text);
        tCPClient.StartConnection();
    }
    private void Disconnect()
    {
        connectButton.enabled = false;
        connectButton.GetComponentInChildren<TMP_Text>().text = "Disconnecting...";
        connectButton.GetComponent<Image>().color = Color.white;

        tCPClient.Disconnect();
    }
    private void Connected()
    {
        connectButton.GetComponentInChildren<TMP_Text>().text = "Disconnect";
        connectButton.GetComponent<Image>().color = Color.lawnGreen;
        connectButton.enabled = true;
    }
    private void Disconnected()
    {
        connectButton.GetComponentInChildren<TMP_Text>().text = "Connect";
        connectButton.GetComponent<Image>().color = Color.softRed;
        connectButton.enabled = true;
        ipInputField.enabled = true;
        portInputField.enabled = true;
    }
    private char PortValidate(string input, int charIndex, char addedChar)
    {
        if(Char.IsDigit(addedChar))
        {
            if ( (!string.IsNullOrEmpty(input)) && ((input[0] == '0') || ( charIndex == 0 && addedChar == '0')))
                return '\0';
            if (int.Parse(input.Insert(charIndex, ""+addedChar))<= 65535)
                return addedChar;

        }
        return '\0';
    }
    public void AddTCPClient(TCPClientScript tcp)
    {
        tCPClient = tcp;
        SetTcpClientScript();
    }
}
