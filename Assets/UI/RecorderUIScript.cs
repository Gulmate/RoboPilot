using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecorderUIScript : MonoBehaviour
{
    [SerializeField] Button tryFindMapperAndController;
    [SerializeField] TMP_InputField fileName;
    [SerializeField] TMP_Text statusText;
    [SerializeField] Button start;
    [SerializeField] Button pause;
    [SerializeField] Button stop;
    [SerializeField] Toggle isLive;
    [SerializeField] TMP_Text speedText;
    [SerializeField] Slider recorderSpeedSlider;
    [SerializeField] uint maxspeed = 100;

    [SerializeField] MovementRecorder recorder;
    void Start()
    {
        SetRecorder(recorder);

    }
    public void SetRecorder(MovementRecorder newRecorder)
    {
        DisAbleEverything(false);
        SetStatusText("Recorder not set", Color.gray);

        if (newRecorder == null) return;

        if(recorder!=null) 
        { 
            recorder.OnLiveChange -= RecorderLiveChange;
            recorder.OnStateChange -= StateChanged;
        }

        recorder = newRecorder;

        recorder.OnLiveChange += RecorderLiveChange;
        recorder.OnStateChange += StateChanged;

        SetSpeedSlider();
        SetRecorderButtons();
        SetLiveToggel();

        //Temporary:
        tryFindMapperAndController.onClick.RemoveAllListeners();
        tryFindMapperAndController.onClick.AddListener(Find);
        //---------

        DisAbleEverything(true);
        SetStatusText("Recorder set", Color.gray);
    }
    private void DisAbleEverything(bool abled)
    {
        tryFindMapperAndController.enabled = abled;
        start.enabled = abled;
        pause.enabled = abled;
        stop.enabled = abled;
        isLive.enabled = abled;
        recorderSpeedSlider.enabled = abled;
    }

    private void SetSpeedSlider()
    {
        recorderSpeedSlider.minValue = 1f;
        recorderSpeedSlider.maxValue = Convert.ToSingle(maxspeed < 1 ? 1 : maxspeed);
        recorderSpeedSlider.wholeNumbers = true;
        recorderSpeedSlider.onValueChanged.AddListener(SpeedChanged);
        recorderSpeedSlider.value = 50;
    }
    private void SetRecorderButtons()
    {
        start.onClick.RemoveAllListeners();
        pause.onClick.RemoveAllListeners();
        stop.onClick.RemoveAllListeners();

        if (recorder == null) return;

        start.onClick.AddListener(recorder.StartRecording);
        pause.onClick.AddListener(recorder.PauseRecording);
        stop.onClick.AddListener(StopRecordingPressed);

    }
    private void SetLiveToggel()
    {
        isLive.onValueChanged.RemoveAllListeners();

        if (recorder == null) return;

        isLive.onValueChanged.AddListener((v => recorder.IsLive = v));

    }
    private void StateChanged(RecorderState state)
    {
        if (recorder == null) return;
        switch (state)
        {
            case RecorderState.Stopped:
                SetStatusText("Stopped", Color.red);
                break;
            case RecorderState.Started:
                if(recorder.IsLive) SetStatusText("Broadcasting...", Color.green);
                else SetStatusText("Recording...", Color.green);
                break;
            case RecorderState.Pauesed:
                SetStatusText("Paused", Color.yellow);
                break;
            default:
                SetStatusText("Unknown State", Color.gray);
                break;
        }
    }
    private void SpeedChanged(float speed)
    {
        if(recorder == null) return;

        recorder.Frequency = ((int)speed);
        if (recorder.Frequency != ((int)speed)) recorderSpeedSlider.SetValueWithoutNotify(recorder.Frequency);
        speedText.text = recorder.Frequency.ToString();
    }
    private void StopRecordingPressed()
    {
        if (recorder == null) return;
        recorder.SaveAndStop(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), fileName.text);
    }
    private void SetStatusText(string text, Color textColor)
    {
        statusText.text = text;
        statusText.color = textColor;
    }
    private void RecorderLiveChange(bool isLive)
    {
        this.isLive.SetIsOnWithoutNotify(isLive);
    }
    //Temporary:
    private void Find()
    {
        if (recorder == null) return;
        var controller = FindAnyObjectByType<RobotRootController>();
        if (controller != null) recorder.RobotController = controller;
        var mapper = FindAnyObjectByType<JointNameMapper>();
        if (mapper != null) recorder.Mapper = mapper;
    }
    //---------
}
