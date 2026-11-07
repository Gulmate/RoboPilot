using System;
using System.IO;
using UnityEngine;

public class FilePickerMapperRelayer : MonoBehaviour
{

    [SerializeField] RuntimeFilePicker filePicker;
    [SerializeField] JointNameMapper mapper;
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
            string text = File.ReadAllText(filepath);
            mapper.ReadMapFromCsv(text);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Could not read file: {exception.Message}");
        }
    }
}
