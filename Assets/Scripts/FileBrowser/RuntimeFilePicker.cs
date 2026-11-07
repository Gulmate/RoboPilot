using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

public class RuntimeFilePicker : MonoBehaviour
{
    [SerializeField] private string[] allowedExtensions = { ".csv" };

    public event Action Opened;
    public event Action Closed;
    public event Action EntriesChanged;
    public event Action<string> ErrorChanged;
    public event Action<string> FileSelected;
    public event Action FileSelectionCanceled;

    public IReadOnlyList<string> Directories => directories;
    public IReadOnlyList<string> Files => files;
    public string CurrentDirectory => currentDirectory;
    public bool IsOpen => isOpen;

    private readonly List<string> directories = new List<string>();
    private readonly List<string> files = new List<string>();
    private string currentDirectory;
    private bool isOpen;

    void Start()
    {

    }

    public void OpenFilePicker()
    {
        if (!RequestAndroidStoragePermission())
        {
            return;
        }

        currentDirectory = GetInitialDirectory();
        isOpen = true;
        Opened?.Invoke();
        RefreshEntries();
    }

    public void CloseFilePicker()
    {
        if (!isOpen)
        {
            return;
        }

        isOpen = false;
        Closed?.Invoke();
        FileSelectionCanceled?.Invoke();
    }

    public void NavigateToParent()
    {
        if (!isOpen)
        {
            return;
        }

        DirectoryInfo parent = Directory.GetParent(currentDirectory);
        if (parent != null)
        {
            currentDirectory = parent.FullName;
            RefreshEntries();
        }
    }

    public void SelectEntry(string path)
    {
        if (!isOpen)
        {
            return;
        }

        if (Directory.Exists(path))
        {
            currentDirectory = path;
            RefreshEntries();
            return;
        }

        if (File.Exists(path))
        {
            SelectFile(path);
        }
    }

    private void SelectFile(string path)
    {
        if (!IsAllowedFile(path))
        {
            ErrorChanged?.Invoke("This file type is not allowed.");
            return;
        }

        //isOpen = false;
        //Closed?.Invoke();
        FileSelected?.Invoke(path);
    }

    private void RefreshEntries()
    {
        directories.Clear();
        files.Clear();
        ErrorChanged?.Invoke(null);

        try
        {
            directories.AddRange(Directory.GetDirectories(currentDirectory));

            foreach (string file in Directory.GetFiles(currentDirectory))
            {
                if (IsAllowedFile(file))
                {
                    files.Add(file);
                }
            }
        }
        catch (Exception exception)
        {
            ErrorChanged?.Invoke(exception.Message);
        }

        EntriesChanged?.Invoke();
    }

    public bool IsAllowedFile(string path)
    {
        if (allowedExtensions == null)
        {
            return false;
        }

        string extension = Path.GetExtension(path);
        foreach (string allowedExtension in allowedExtensions)
        {
            if (string.Equals(
                    NormalizeExtension(allowedExtension),
                    extension,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private string GetInitialDirectory()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        const string externalStorage = "/storage/emulated/0";
        if (Directory.Exists(externalStorage))
        {
            return externalStorage;
        }
#endif
        return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    }

    private bool RequestAndroidStoragePermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(
                Permission.ExternalStorageRead))
        {
            Permission.RequestUserPermission(Permission.ExternalStorageRead);
            return false;
        }
#endif
        return true;
    }

    private static string NormalizeExtension(string extension)
    {
        if (string.IsNullOrEmpty(extension))
        {
            return string.Empty;
        }

        return extension.StartsWith(".")
            ? extension
            : "." + extension;
    }
}
