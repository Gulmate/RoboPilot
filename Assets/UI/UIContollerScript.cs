using System.Collections.Generic;
using UnityEngine;

public class UIContollerScript : MonoBehaviour
{
    [SerializeField] Canvas playerUI;
    [SerializeField] Canvas fileBrowserUI;
    [SerializeField] List<Canvas> StartUIList;
    [SerializeField] uint uiIndex = 0;

    [SerializeField] private readonly List<Canvas> managedUIs = new List<Canvas>();

    void Start()
    {
        BuildManagedUIList();

        SwitchToX(uiIndex);
    }

    private void OnDestroy()
    {
        foreach (Canvas ui in managedUIs)
        {
            if (ui == null)
                continue;

            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null){
                uiScript.OnSwitchUI -= SwitchToNext;
                uiScript.OnSwitchUIWithRemove -= SwitchToNextWithRemove;
            }
        }
    }

    private void BuildManagedUIList()
    {
        managedUIs.Clear();

        if (StartUIList != null)
        {
            foreach (Canvas ui in StartUIList)
                AddManagedUI(ui);
        }

        // Keep the two old fields working when they are not already in UIList.
        AddManagedUI(playerUI);
        AddManagedUI(fileBrowserUI);
    }

    public void AddManagedUI(Canvas ui)
    {
        if (ui != null && !managedUIs.Contains(ui)){
            managedUIs.Add(ui);
            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null)
            {
                uiScript.OnSwitchUI += SwitchToNext;
                uiScript.OnSwitchUIWithRemove += SwitchToNextWithRemove;
            }
            ui.gameObject.SetActive(false);
            if (managedUIs.Count == 1)
            {
                SwitchToX(0);
            }
        }
    }
    public void RemoveManagedUI(Canvas ui)
    {
        if (managedUIs.Contains(ui)){
            int v = managedUIs.FindIndex(canvas => canvas == ui);

            managedUIs.Remove(ui);

            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null)
            {
                uiScript.OnSwitchUI -= SwitchToNext;
                uiScript.OnSwitchUIWithRemove -= SwitchToNextWithRemove;
                uiScript.Deactivate();
            }

            ui.gameObject.SetActive(false);

            if (uiIndex == v)
            {
                SwitchToX((uint)v);
            }
            else if(uiIndex > v && v >= 0)
            {
                uiIndex--;
            }
        }
    }

    private void DisableUIs()
    {
        foreach (Canvas ui in managedUIs)
        {
            if (ui == null)
                continue;

            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null)
                uiScript.Deactivate();
            ui.gameObject.SetActive(false);
        }
    }
    public void SwitchToNext()
    {
        if (managedUIs.Count == 0)
            return;

        uint nextIndex = (uint)(((uiIndex + 1) % (uint)managedUIs.Count));
        SwitchToX(nextIndex);
    }

    public void SwitchToNextWithRemove()
    {
        if (managedUIs.Count == 0)
            return;

        var current = managedUIs[(int)uiIndex];

        uint nextIndex = (uint)(((uiIndex + 1) % (uint)managedUIs.Count));
        SwitchToX(nextIndex);

        RemoveManagedUI(current);
    }

    public void SwitchToX(uint index)
    {
        if (managedUIs.Count == 0)
            return;

        uiIndex = index % (uint)managedUIs.Count;

        DisableUIs();

        Canvas activeUI = managedUIs[(int)uiIndex];
        activeUI.gameObject.SetActive(true);

        SwitchUIBse uiScript = activeUI.GetComponent<SwitchUIBse>();
        if (uiScript != null)
            uiScript.Activate();
    }
}
