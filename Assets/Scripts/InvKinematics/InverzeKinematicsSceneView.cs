using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InverzeKinematicsSceneView : MonoBehaviour
{

    [SerializeField] Button connectButton;
    [SerializeField] Button startButton;
    [SerializeField] Button hideButton;

    [SerializeField] TMP_InputField ipInputField;
    [SerializeField] TMP_InputField portInputField;

    [SerializeField] RawImage cameraFeedImage;

    [SerializeField] RobotCommunication robotCommunication;

    [SerializeField] OffsetCalculator offsetCalculator;

    [SerializeField] GameObject canvas;

    private bool isConnectedToServer = false;
    private bool isStarted = false;

    private float sendInterval = 0.1f;
    private float timer = 0f;

    void Start()
    {
        connectButton.onClick.AddListener(ConnectButtonPressed);
        startButton.onClick.AddListener(StartButtonPressed);
        hideButton.onClick.AddListener(HideButtonPressed);

        robotCommunication.connectedToServer += (sender, args) =>
        {
            isConnectedToServer = true;
        };

        robotCommunication.disconnectedFromServer += (sender, args) =>
        {
            isConnectedToServer = false;
        };

        HideButtonPressed();
        ConnectButtonPressed();
        StartButtonPressed();
    }

    void Update()
    {
        if (isConnectedToServer && isStarted)
        {
            timer += Time.deltaTime;

            if (timer >= sendInterval)
            {
                //SetRawImage();
                JsonMessage calculatedPos = offsetCalculator.CalculatePos();
                sendOffsets(calculatedPos);
                timer = 0f;
            }
        }
    }

    async void ConnectButtonPressed()
    {
        //robotCommunication.ServerIP= ipInputField.text;
        //robotCommunication.ServerPort = portInputField.text;
        try
        {
            await robotCommunication.Connect();
            ipInputField.interactable = false;
            portInputField.interactable = false;
            connectButton.interactable = false;
        }
        catch (Exception ex)
        {
            Debug.LogError("Failed to connect to server: " + ex.Message);
        }
    }

    void StartButtonPressed()
    {
        isStarted = true;
        startButton.interactable = false;
    }

    void HideButtonPressed()
    {
        canvas.SetActive(false);
    }

    void SetRawImage(Texture2D texture)
    {
        //TODO: Implement camera feed functionality
    }

    async void sendOffsets(JsonMessage calculatedPos)
    {
        await robotCommunication.SendMessage(calculatedPos);

    }
}
