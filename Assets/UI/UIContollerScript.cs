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

        foreach (Canvas ui in managedUIs)
        {
            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null)
            {
                uiScript.OnSwitchUI += SwitchToNext;
            }
        }

        SwitchToX(uiIndex);
    }

    private void OnDestroy()
    {
        foreach (Canvas ui in managedUIs)
        {
            if (ui == null)
                continue;

            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null)
                uiScript.OnSwitchUI -= SwitchToNext;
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
        if (ui != null && !managedUIs.Contains(ui))
            managedUIs.Add(ui);
    }
    public void RemoveManagedUI(Canvas ui)
    {
        if (managedUIs.Contains(ui)){
            managedUIs.Remove(ui);
            SwitchUIBse uiScript = ui.GetComponent<SwitchUIBse>();
            if (uiScript != null)
            {
                uiScript.OnSwitchUI -= SwitchToNext;
                uiScript.Deactivate();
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
