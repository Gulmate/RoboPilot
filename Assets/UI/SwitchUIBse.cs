using System;
using UnityEngine;

public class SwitchUIBse : MonoBehaviour
{
    public Action OnSwitchUI;
    public Action OnSwitchUIWithRemove;
    public bool IsActive {  
        get{
            return isActive;
        } 
        private set {
            isActive = value;
        }
    }
    private bool isActive = false;
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
