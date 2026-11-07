using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class RobotStateSaver : MonoBehaviour
{
    [SerializeField] private RobotRootController robotController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SaveCurrentStateToJson() { 
        var listLinks = new List<LinkData>();
        foreach(var robotLink in robotController.GetComponentsInChildren<RobotLink>())
        {
            var linkData = new LinkData(robotLink);
            listLinks.Add(linkData);
            Debug.Log("Link data:"+linkData.linkName+" - "+linkData.jointData.jointName);
        }
        var robotData = new RobotData{ links = listLinks};
        var json = JsonUtility.ToJson(robotData);

        var saveFilePath = Path.Combine(Application.persistentDataPath, "robotData.json");
        File.WriteAllText(saveFilePath, json);

        Debug.Log("Save successful! Path: " + saveFilePath);
    }
}
