using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MovementRecorder : MonoBehaviour
{
    [SerializeField] public JointNameMapper     Mapper;
    [SerializeField] public RobotRootController RobotController;
    [SerializeField] private bool               headerDone = false;
    [SerializeField] private RecorderState      state = RecorderState.Stopped;
    [SerializeField] private bool               isLive = false;
    [SerializeField] private int                frequency = 50;
    [SerializeField] private float              recordingTime = 0.0f;
    [SerializeField] private float              deltaTime = 0.0f;
    [SerializeField] private List<string>       recordingLines = new List<string>();
    [SerializeField] public string              separator = ",";
    [SerializeField] public string              lineSeparator = "\n";

    public Action<string>                       OnRecord;
    public Action<RecorderState>                OnStateChange;
    public Action<bool>                         OnLiveChange;
    //Temp, For testing:
    [SerializeField] private string             fileType = ".csv";
    public int Frequency
    {
        get { return frequency; }
        set { if (value < 1) frequency = 1; else frequency = value; }
    }
    public float PeriodTime
    {
        get { return (1.0f / Frequency); }
    }

    public RecorderState State {
        get { return state; }
        private set { if (value != state) { state = value; OnStateChange(state); } }
    }

    public bool IsLive
    {
        get { return isLive; }
        set { if (value != isLive) { ResetMembers(); isLive = value; OnLiveChange(isLive); } }
    }

    // Update is called once per frame
    void Update()
    {
        if(State  == RecorderState.Stopped || State == RecorderState.Pauesed || RobotController == null) return;
        deltaTime += Time.deltaTime;
        recordingTime += Time.deltaTime;
        if (deltaTime >= PeriodTime)
        {
            deltaTime = 0;
            Record();
        }
    }
    private void Record() 
    {
        if(State != RecorderState.Started || RobotController == null) return;

        var namesAndAngles = RobotController.GetNamesWithRotationAnglesRad();

        if(!headerDone)
        {
            var headerLine = "t";
            foreach (var (jointName, _) in namesAndAngles)
            {
                var nameToSave = jointName;

                if (Mapper != null){
                    var originalName = Mapper.GetOriginalName(jointName);
                    if (!string.IsNullOrEmpty(originalName))
                        nameToSave = originalName;
                }

                if (!string.IsNullOrEmpty(headerLine))
                    headerLine += separator;
                headerLine += nameToSave;
            }
            RecordLine(headerLine);
            headerDone = true;
        }
        var lineContent = ""+recordingTime.ToString().Replace(",", ".");

        foreach (var (_, angle) in namesAndAngles)
        {
            if (!string.IsNullOrEmpty(lineContent))
                lineContent += separator;
            lineContent += angle.ToString().Replace(",",".");
        }

        RecordLine(lineContent);
    }

    private void RecordLine(string line)
    {
        if (IsLive) OnRecord?.Invoke(line);
        else recordingLines.Add(line);
    }

    public string GetRecordingContent()
    {
        string content = "";
        foreach (string line in recordingLines)
        {
            if (string.IsNullOrEmpty(content))
            {
                content = line;
            }
            else
            {
                content += lineSeparator+line;
            }
        }
        return content;
    }
    public void StartRecording()
    {
        State = RecorderState.Started;
    }
    public void PauseRecording()
    {
        State = RecorderState.Pauesed;
    }
    public void StopRecording()
    {
        State = RecorderState.Stopped;
        IsLive = false;
        ResetMembers();
    }
    private void ResetMembers()
    {
        headerDone = false;
        deltaTime = 0.0f;
        recordingTime = 0.0f;
        recordingLines = new List<string>();
    }
    public void SaveAndStop(string location, string filename)
    {
        var content = GetRecordingContent();
        File.AppendAllTextAsync(Path.Combine(location,filename+fileType), content);
        StopRecording();
    }
}
public enum RecorderState
{
    Stopped,
    Started,
    Pauesed
}
