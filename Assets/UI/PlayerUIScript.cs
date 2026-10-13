using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIScript : MonoBehaviour
{
    [SerializeField] AdvancedPlayer player;
    [SerializeField] Button start;
    [SerializeField] Button pause;
    [SerializeField] Button stop;
    [SerializeField] Toggle isLive;
    [SerializeField] Slider slider;
    [SerializeField] TMP_Text speedText;
    [SerializeField] Slider speedSlider;
    [SerializeField] uint maxspeed=10;
    void Start()
    {
        stop.onClick.AddListener(TaskOnClick);
        isLive.enabled = false;
        SetSpeedSlider();
    }

    void TaskOnClick()
    {
        Debug.Log("You have clicked the button!");
    }

    // Update is called once per frame
    void Update()
    {
        speedText.text = Math.Round(player.Speed, 2) + "x";
    }

    private void SetSpeedSlider()
    {
        speedSlider.minValue = 0.1f;
        speedSlider.maxValue = Convert.ToSingle(maxspeed == 0 ? 1 : maxspeed);
        speedSlider.onValueChanged.AddListener(SpeedChanged);
    }
    private void SpeedChanged(float newValue)
    {
        var speed = Convert.ToSingle(Math.Round(newValue, 2));
        player.Speed = speed;
        Debug.Log($"Speed {speed}");
    }
}
