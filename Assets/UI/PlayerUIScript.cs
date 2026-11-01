using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIScript : MonoBehaviour
{
    [SerializeField] AdvancedPlayer player;
    [SerializeField] TCPClientScript tCPClient;
    [SerializeField] Button connect;
    [SerializeField] Button selecMapping;
    [SerializeField] Button start;
    [SerializeField] Button pause;
    [SerializeField] Button stop;
    [SerializeField] Toggle isLive;
    [SerializeField] Slider slider;
    [SerializeField] TMP_Text speedText;
    [SerializeField] Slider speedSlider;
    [SerializeField] uint maxspeed=10;
    float lastValue;
    bool lastLive;
    float lastSpeed;

    public Action OnOpenFilePicker;

    void Start()
    {
        //for now only replay
        isLive.enabled = false;
        connect.onClick.AddListener(() => Connect());
        selecMapping.onClick.AddListener(() => OnOpenFilePicker?.Invoke());
        start.onClick.AddListener(()=>player.StartPlayer());
        pause.onClick.AddListener(() => player.PausePlayer());
        stop.onClick.AddListener(() => player.StopPlayer());
        SetSpeedSlider();
        SetTimeSlider();
        SetLiveToggle();
        tCPClient.OnDisconnected += Disconnect;
    }

    // Update is called once per frame
    void Update()
    {
        slider.maxValue = player.LastIndex;
        var idx = player.PlayIndex;
        if (lastValue != idx)
        {
            slider.SetValueWithoutNotify(idx);
            lastValue = idx;
        }
        var live = player.IsLive;

        if (lastLive != live)
        {
            isLive.SetIsOnWithoutNotify(live);
            lastLive = live;
        }
        if(player.IsLive)
            isLive.enabled= false;
        else
            isLive.enabled = player.IsLiveData;

        var speed = player.Speed;
        if (!lastSpeed.Equals(speed))
        {
            speedSlider.SetValueWithoutNotify(speed);
            speedText.text = Math.Round(speed, 2) + "x";
            lastSpeed = speed;
        }
        if(!speed.Equals(speedSlider.value))
            speedSlider.SetValueWithoutNotify(speed);
    }
    private void Connect()
    {
        connect.enabled = false;
        tCPClient.StartConnection();
    }
    private void Disconnect()
    {
        connect.enabled = true;
    }
    private void SetLiveToggle()
    {
        isLive.SetIsOnWithoutNotify(false);
        isLive.onValueChanged.AddListener(LiveChanged);
    }
    private void LiveChanged(bool newValue)
    {
        if(newValue)
            player.SwitchToLive();
    }
    private void SetTimeSlider()
    {
        slider.wholeNumbers = true;
        slider.minValue = 0;
        slider.onValueChanged.AddListener(TimeChanged);
    }
    private void TimeChanged(float newValue)
    {
        player.JumpTo(Convert.ToInt32(newValue));
    }

    private void SetSpeedSlider()
    {
        speedSlider.minValue = 0.1f;
        speedSlider.maxValue = Convert.ToSingle(maxspeed == 0 ? 1 : maxspeed);
        speedSlider.onValueChanged.AddListener(SpeedChanged);
    }
    private void SpeedChanged(float newValue)
    {
        player.Speed = Convert.ToSingle(Math.Round(newValue, 2));
    }
}
