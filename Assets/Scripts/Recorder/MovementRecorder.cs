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
    [SerializeField] private float              deltaTime = 0.0f;
    [SerializeField] private List<string>       recordingLines = new List<string>();
    [SerializeField] public string              separator = ",";
    [SerializeField] public string              lineSeparator = "\n";

    public Action<string>                       OnRecord;
    //Temp, For testing:
    [SerializeField] private string             fileType = ".csv";
    public int Frequency
    {
        get { return frequency; }
        set { if (value < 1) frequency = 1; else frequency = value; }
    }
    public float PeriodTime
    {
        get { return (60 / Frequency); }
    }

    // Update is called once per frame
    void Update()
    {
        if(state  == RecorderState.Stopped || state == RecorderState.Pauesed || RobotController == null) return;
        deltaTime += Time.deltaTime;
        if(deltaTime >= PeriodTime)
        {
            deltaTime = 0;
            Record();
        }
    }
    private void Record() 
    {
        if(state != RecorderState.Started || RobotController == null) return;

        var namesAndAngles = RobotController.GetNamesWithRotationAnglesRad();

        if(!headerDone)
        {
            var headerLine = "";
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
        var lineContent = "";

        foreach (var (_, angle) in namesAndAngles)
        {
            if (!string.IsNullOrEmpty(lineContent))
                lineContent += separator;
            lineContent += angle;
        }

        RecordLine(lineContent);
    }

    private void RecordLine(string line)
    {
        if (isLive) OnRecord?.Invoke(line);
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
        state = RecorderState.Started;
    }
    public void PauseRecording()
    {
        state = RecorderState.Pauesed;
    }
    public void StopRecording()
    {
        state = RecorderState.Stopped;
        headerDone = false; 
        deltaTime = 0.0f;
        recordingLines = new List<string>();
        isLive = false;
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
