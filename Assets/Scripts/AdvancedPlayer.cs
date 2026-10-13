using System.Collections.Generic;
using UnityEngine;

public class AdvancedPlayer : MonoBehaviour
{
    [SerializeField] private JointNameMapper mapper;
    [SerializeField] private RobotRootController robotController;

    [SerializeField] private bool isPlaying = false;
    public bool IsPlaying
    {
        get { return isPlaying; }
        private set { isPlaying = value; }
    }

    [SerializeField] private float currentTime = 0.0f;
    public float CurrentTime
    {
        get { return currentTime; }
        private set { currentTime = value; }
    }

    public float EndTime
    {
        get { return GetTime(LastIndex); }
    }

    [SerializeField] private float speed = 1.0f;
    public float Speed
    {
        get { return speed; }
        set {
            if (!isLive && value > 0)
                speed = value;
        }
    }

    [SerializeField] private bool isLiveData = false;
    public bool IsLiveData
    {
        get { return isLiveData; }
        private set { isLiveData = value; }
    }

    [SerializeField] private bool isLive = false;
    public bool IsLive
    {
        get { return isLive; }
        private set {
            if (value == true && IsLiveData)
            {
                Speed = 1.0f;
                isLive = value;
                IsPlaying = true;
            }
            else if (value == false)
                isLive = value;
        }
    }

    [SerializeField] private int playIndex = 0;
    public int PlayIndex
    {
        get { return playIndex; }
        private set { playIndex = value; }
    }
    public int LastIndex
    {
        get { return data==null? 0 : data.Count - 1; }
    }
    //TODO: Put the data storage to another class
    [SerializeField] private string[] header = null;
    [SerializeField] private List<float[]> data = null;

    void Update()
    {
        if (IsPlaying)
        {
            if (IsLive)
            {
                var lastIdx = LastIndex;
                if (lastIdx != PlayIndex)
                {
                    SetCurrentLine();
                    PlayIndex = lastIdx;
                }
            }
            else
            {
                if (PlayIndex == 0)
                {
                    SetCurrentLine();
                    CurrentTime = GetTime(PlayIndex);
                    PlayIndex++;
                }
                else
                {
                    CurrentTime += Time.deltaTime * Speed;
                    if (GetTime(PlayIndex) <= CurrentTime)
                    {
                        SetCurrentLine();
                        PlayIndex++;
                    }
                }
                if (PlayIndex > LastIndex && !IsLiveData)
                {
                    PlayIndex = 0;
                    IsPlaying = false;
                }
                if (PlayIndex > LastIndex)
                {
                    PlayIndex = LastIndex;
                    if (isLiveData)
                        SwitchToLive();
                }

            }
        }

    }
    public void Reset()
    {
        IsLive = false;
        IsLiveData = false;
        IsPlaying = false;
        CurrentTime = 0.0f;
        Speed = 1.0f;
        PlayIndex = 0;
    }

    public void AddHeader(string[] newHeader)
    {
        header = newHeader;
    }

    public void AddData(float[] newLine)
    {
        if (data == null) data = new List<float[]>();
        data.Add(newLine);
    }
    public void StartPlayer()
    {
        if(data !=null)
            IsPlaying = true;
    }
    public void PausePlayer()
    {
        IsPlaying = false;
        IsLive = false;
    }
    public void LiveInput()
    {
        IsLiveData = true;
    }
    public void SwitchToLive()
    {
        IsLive = true;
    }
    public void JumpTo(int idx)
    {
        if( idx<0 || LastIndex < idx) 
            return;
        CurrentTime = GetTime(idx);
        PlayIndex = idx;
        IsLive = false;
        if (!IsPlaying) 
            SetCurrentLine();
    }
    private void SetCurrentLine()
    {
        if (GetData(PlayIndex) == null) 
            return;
        for (int i = 1; i < GetData(PlayIndex).Length; i++)
        {
            if (mapper != null)
            {
                var name = mapper.GetJointName(header[i]);
                if (name != null)
                {
                    robotController.RotateJointRad(name, GetData(PlayIndex)[i]);
                    continue;
                }

            }
            robotController.RotateJointRad(header[i], GetData(PlayIndex)[i]);
        }
    }
    private float[] GetData(int index)
    {
        if (data == null) 
            return null;
        if (LastIndex < index) 
            return null;

        return data[index];
    }
    private float GetTime(int idx)
    {
        return GetData(idx)[0];
    }
}
