using System;
using System.Collections.Generic;
using UnityEngine;

public class AdvancedPlayer : MonoBehaviour
{
    [SerializeField] private JointNameMapper mapper;
    [SerializeField] private RobotRootController robotController;

    public bool IsPlaying
    {
        get { return State == PlayerState.PlayLive || State == PlayerState.PlayLiveable || State == PlayerState.Play; }
        private set { }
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
            if (State != PlayerState.PlayLive && value > 0)
                speed = value;
        }
    }

    public bool IsLiveData
    {
        get { return State == PlayerState.PlayLive || State == PlayerState.PlayLiveable || State == PlayerState.PausedLiveable; }
        private set { }
    }

    public bool IsLive
    {
        get { return State == PlayerState.PlayLive; }
        private set { }
    }

    //Next frameIdx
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

    [SerializeField] private PlayerState state = PlayerState.Paused;
    public PlayerState State
    {
        get { return state; }
        private set { 
            if(state != value){
                if(value == PlayerState.PlayLive)
                    Speed = 1.0f;
                state = value;
                stateChanged?.Invoke(value);
            }
        }
    }

    public Action<PlayerState> stateChanged;

    //TODO: Put the data storage to another class
    [SerializeField] private string[] header = null;
    [SerializeField] private List<float[]> data = null;

    void Update()
    {
        PlayerUpdate();
    }
    public void Reset()
    {
        CurrentTime = 0.0f;
        Speed = 1.0f;
        PlayIndex = 0;

        State = PlayerState.Paused;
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
        switch (State)
        {
            case PlayerState.Paused:
            case PlayerState.Play:
                State = PlayerState.Play;
                break;
            case PlayerState.PausedLiveable:
            case PlayerState.PlayLiveable:
                State = PlayerState.PlayLiveable;
                break;
            case PlayerState.PlayLive:
                break;
        }
    }
    public void PausePlayer()
    {
        switch (State)
        {
            case PlayerState.Paused:
            case PlayerState.Play:
                State = PlayerState.Paused;
                break;
            case PlayerState.PausedLiveable:
            case PlayerState.PlayLiveable:
            case PlayerState.PlayLive:
                State = PlayerState.PausedLiveable;
                break;
        }
    }

    public void StopPlayer()
    {
        switch (State)
        {
            case PlayerState.Paused:
            case PlayerState.Play:
                State = PlayerState.Paused;
                JumpTo(0);
                break;
            case PlayerState.PausedLiveable:
            case PlayerState.PlayLiveable:
            case PlayerState.PlayLive:
                State = PlayerState.PausedLiveable;
                JumpTo(0);
                break;
        }
    }

    public void LiveInput()
    {
        switch (State)
        {
            case PlayerState.Paused:
                State = PlayerState.PausedLiveable;
                break;
            case PlayerState.Play:
                State = PlayerState.PlayLiveable;
                break;
            case PlayerState.PausedLiveable:
            case PlayerState.PlayLiveable:
            case PlayerState.PlayLive:
                break;
        }
    }
    public void SwitchToLive()
    {
        switch (State)
        {
            case PlayerState.Paused:
            case PlayerState.Play:
                break;
            case PlayerState.PausedLiveable:
            case PlayerState.PlayLiveable:
            case PlayerState.PlayLive:
                State = PlayerState.PlayLive;
                break;
        }
    }
    public void JumpTo(int idx)
    {
        if( idx<0 || LastIndex < idx) 
            return;
        CurrentTime = GetTime(idx);
        PlayIndex = idx;

        switch (State)
        {
            case PlayerState.Paused:
            case PlayerState.Play:
            case PlayerState.PausedLiveable:
            case PlayerState.PlayLiveable:
                SetCurrentLine();
                break;

            case PlayerState.PlayLive:
                SetCurrentLine();
                State = PlayerState.PlayLiveable;
                break;
        }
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

    public enum PlayerState
    {
        Paused,
        PausedLiveable,
        Play,
        PlayLiveable,
        PlayLive
    }
    private void PlayerUpdate()
    {
        switch (State)
        {
            case PlayerState.Paused:
                break;

            case PlayerState.Play:
                CurrentTime += Time.deltaTime * Speed;
                if (GetTime(PlayIndex) <= CurrentTime)
                {
                    SetCurrentLine();
                    PlayIndex++;
                }
                if (PlayIndex > LastIndex)
                {
                    PlayIndex = 0;
                    State = PlayerState.Paused;
                }
                break;

            case PlayerState.PausedLiveable:
                break;

            case PlayerState.PlayLiveable:
                CurrentTime += Time.deltaTime * Speed;
                if (GetTime(PlayIndex) <= CurrentTime)
                {
                    SetCurrentLine();
                    PlayIndex++;
                }
                if (PlayIndex > LastIndex)
                {
                    PlayIndex = LastIndex;
                    SwitchToLive();
                }
                break;

            case PlayerState.PlayLive:
                var lastIdx = LastIndex;
                if (lastIdx != PlayIndex)
                {
                    SetCurrentLine();
                    PlayIndex = lastIdx;
                }
                break;
        }
    }

}
