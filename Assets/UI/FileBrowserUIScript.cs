using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileBrowserUIScript : SwitchUIBse
{
    [SerializeField] private RuntimeFilePicker filePicker;
    [SerializeField] private TMP_Text currentPathText;
    [SerializeField] private Button upButton;
    [SerializeField] private ScrollRect scrollView;
    [SerializeField] private Button fileEntryPrefab;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private Button cancelButton;
    [SerializeField, Min(1f)] private float entryHeight = 50f;
    [SerializeField, Min(0f)] private float entrySpacing = 4f;

    private readonly List<Button> entryButtons = new List<Button>();

    public bool RemoveAfterCancel = false;

    void Start()
    {
        if (filePicker == null)
        {
            Debug.LogError("FileBrowserUIScript: File picker is not assigned.", this);
            return;
        }

        if (upButton != null)
        {
            upButton.onClick.AddListener(filePicker.NavigateToParent);
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.AddListener(filePicker.CloseFilePicker);
        }

        if (scrollView == null)
        {
            Debug.LogError("FileBrowserUIScript: Scroll View is not assigned.", this);
        }

        if (fileEntryPrefab == null)
        {
            Debug.LogError("FileBrowserUIScript: File Entry Prefab is not assigned.", this);
        }

        filePicker.EntriesChanged += RefreshEntries;
        filePicker.ErrorChanged += SetError;
        filePicker.Closed += OnClose;
    }
    public void OnClose()
    {
        if (RemoveAfterCancel)
            OnSwitchUIWithRemove?.Invoke();
        else
            OnSwitchUI?.Invoke();
    }
    private void OnEnable()
    {
        Debug.Log("UI Enabled");
        StartPicker();
        if (filePicker.IsOpen)
            RefreshEntries();
    }
    public void StartPicker()
    {
        Debug.Log("StartPicker");
        if (filePicker == null)
            return;
        filePicker.OpenFilePicker();
    }

    private void RefreshEntries()
    {
        SetPath(filePicker.CurrentDirectory);
        SetEntries(filePicker.Directories, filePicker.Files);
    }

    private void SetPath(string path)
    {
        if (currentPathText != null)
        {
            currentPathText.text = path;
        }
    }

    private void SetError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message ?? string.Empty;
            errorText.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }
    }

    private void SetEntries(
        IReadOnlyList<string> directories,
        IReadOnlyList<string> files)
    {
        ClearEntries();

        if (scrollView == null || fileEntryPrefab == null)
        {
            return;
        }

        ConfigureContentLayout();

        foreach (string directory in directories)
        {
            AddEntry("[DIR] " + System.IO.Path.GetFileName(directory), directory);
        }

        foreach (string file in files)
        {
            AddEntry(System.IO.Path.GetFileName(file), file);
        }

        scrollView.verticalNormalizedPosition = 1f;
    }

    private void AddEntry(string label, string path)
    {
        Button entry = Instantiate(fileEntryPrefab, scrollView.content);
        entry.gameObject.SetActive(true);

        LayoutElement layoutElement = entry.GetComponent<LayoutElement>();
        if (layoutElement == null)
        {
            layoutElement = entry.gameObject.AddComponent<LayoutElement>();
        }

        layoutElement.minHeight = entryHeight;
        layoutElement.preferredHeight = entryHeight;

        TMP_Text text = entry.GetComponentInChildren<TMP_Text>();
        if (text != null)
        {
            text.text = label;
        }
        Debug.Log("Entry added: " + label);

        entry.onClick.AddListener(() => filePicker.SelectEntry(path));
        entryButtons.Add(entry);
    }

    private void ConfigureContentLayout()
    {
        RectTransform content = scrollView.content;
        if (content == null)
        {
            Debug.LogError("FileBrowserUIScript: Scroll View content is not assigned.", this);
            return;
        }

        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        if (layout == null)
        {
            layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        layout.spacing = entrySpacing;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter contentSizeFitter =
            content.GetComponent<ContentSizeFitter>();
        if (contentSizeFitter == null)
        {
            contentSizeFitter = content.gameObject.AddComponent<ContentSizeFitter>();
        }

        contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private void ClearEntries()
    {
        foreach (Button entry in entryButtons)
        {
            if (entry != null)
            {
                Destroy(entry.gameObject);
            }
        }

        entryButtons.Clear();
    }
}
