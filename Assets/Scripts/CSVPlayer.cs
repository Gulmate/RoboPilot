using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CSVPlayer : MonoBehaviour
{
    [SerializeField] private bool useAdvancePlayer;
    [SerializeField] private bool simulateLive;
    [SerializeField] private float liveSimulateSpeed = 1.0f;
    [SerializeField] private float currentSimulateTime = 0.0f;
    [SerializeField] private int playbackSimulateIndex = 0;
    [SerializeField] private AdvancedPlayer advancePlayer;
    [SerializeField] private bool isPlaybackActive = false;
    [SerializeField] private int playbackIndex = 0;
    [SerializeField] private float currentTime = 0.0f;
    [SerializeField] private TextAsset csvFile;
    [SerializeField] private RobotRootController robotController;
    [SerializeField] private TextAsset mapCSV;
    [SerializeField] private JointNameMapper mapper;
    public float playbackSpeed = 1.0f;

    public string[] header;
    public List<float[]> valueLines;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (useAdvancePlayer)
        {
            if (csvFile != null)
            {
                /*
                ReadIn();
                /*
                advancePlayer.AddHeader(header);
                /*
                if (!simulateLive)
                {
                    foreach (var line in valueLines)
                    {
                        advancePlayer.AddData(line);
                    }
                }
                else
                {
                    advancePlayer.LiveInput();
                }
                */
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (useAdvancePlayer && simulateLive)
        {
            currentSimulateTime += Time.deltaTime;
            if (currentSimulateTime > liveSimulateSpeed)
            {
                currentSimulateTime -= liveSimulateSpeed;
                advancePlayer.AddData(valueLines[playbackSimulateIndex]);
                playbackSimulateIndex++;
                if(playbackSimulateIndex >= valueLines.Count)
                    playbackSimulateIndex = 0;
            }
        }
        */
        if (isPlaybackActive){
            if (playbackIndex == 0)
            {
                SetCurrentLine();
                playbackIndex++;
            }
            else
            {
                currentTime += Time.deltaTime * playbackSpeed;
                if (valueLines[playbackIndex][0] <= currentTime)
                {
                    SetCurrentLine();
                    playbackIndex++;
                }
            }
            if (playbackIndex >= valueLines.Count)
            {
                playbackIndex = 0;
                isPlaybackActive = false;
            }
        }

    }
    public void PlayBack()
    {
        ReadIn();
        isPlaybackActive = true;
    }
    public void ReadIn()
    {
        Reset();
        string[] lines = csvFile.text.Split("\n")
            .Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
        header = lines[0].Split(",");
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Split(",");
            float[] floatLine = new float[line.Length];

            //Debug.Log(lines[i]);
            for(int j  = 0; j < line.Length; j++)
            {
                //Debug.Log("Teszt" + line[j]);
                floatLine[j] = float.Parse(line[j], 
                    CultureInfo.InvariantCulture.NumberFormat);
                //Debug.Log(""+floatLine[j]);
            }

            valueLines.Add(floatLine);
        }
        if(mapper != null&& mapCSV != null)
        {
            mapper.ReadMapFromCsv(mapCSV.text);
            Debug.Log("Map csv read");
        }

    }
    private void Reset()
    {
        isPlaybackActive = false;
        playbackIndex = 0;
        currentTime = 0.0f;
        valueLines = new List<float[]>();
        header = null;
    }
    private void SetCurrentLine()
    {
        //Skip time (0 index)
        Debug.Log("Replaying " + playbackIndex);
        for (int i = 1; i < valueLines[playbackIndex].Length; i++)
        {
            if (mapper != null)
            {
                var name = mapper.GetJointName(header[i]);
                if(name != null)
                {
                    robotController.RotateJointRad(name, valueLines[playbackIndex][i]);
                    continue;
                }

            }
            robotController.RotateJointRad(header[i], valueLines[playbackIndex][i]);
        }
    }

    public void Resume()
    {
        isPlaybackActive = true;
    }

    public void Pause()
    {
        isPlaybackActive = false;
    }
    public void ResetRobot()
    {
        robotController.ResetRobot();
    }
}
