using System;
using System.IO;
using Unity.Loading;
using UnityEngine;

public class FilePickerSTLImporterRelayer : MonoBehaviour
{

    [SerializeField] RuntimeFilePicker filePicker;
    [SerializeField] STLImporter STLImporter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        filePicker.FileSelected += FileSelected;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void FileSelected(string filepath)
    {
        if (!File.Exists(filepath))
        {
            Debug.LogError($"File does not exist: {filepath}");
            return;
        }

        try
        {
            STLImporter.LoadFile(filepath);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Could not read file: {exception.Message}");
        }
    }
}
