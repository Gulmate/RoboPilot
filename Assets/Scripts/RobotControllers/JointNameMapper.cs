using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class JointNameMapper : MonoBehaviour
{
    [SerializeField]JointMap jointMap;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddMap(JointMap map)
    {
        jointMap = map;
    }
    public string GetJointName(string name)
    {
        return jointMap.FindJointName(name);
    }
    public string GetOriginalName(string jointName)
    {
        return jointMap.FindOriginalName(jointName);
    }
    public void ReadMapFromJson(string json)
    {
        jointMap = JsonUtility.FromJson<JointMap>(json);
    }
    public void AddPair(string name, string value)
    {
        jointMap.AddPair(name, value);
    }
    public void ReadMapFromCsv(string csv)
    {
        string[] lines = csv.Split("\n")
            .Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
        if(lines.Length != 2)
        {
            Debug.LogWarning("CSV Map doesn't contain exactly 2 lines");
            return;
        }
        var header = lines[0].Split(",");
        var values = lines[1].Split(",");
        if (header.Length != values.Length)
        {
            Debug.LogWarning("CSV Map lines length not match");
            return;
        }
        for (var i=0; i<header.Length; i++)
        {
            AddPair(header[i], values[i]);
        }
    }

}
[Serializable]
public struct JointMap
{
    public List<JointName> names;
    public readonly string FindJointName(string name)
    {
        foreach(var item in names)
        {
            if (item.nameInData.Equals(name))
            {
                return item.robotJointName;
            }
        }
        return null;
    }
    public readonly string FindOriginalName(string jointName)
    {
        foreach (var item in names)
        {
            if (item.robotJointName.Equals(jointName))
            {
                return item.nameInData;
            }
        }
        return null;
    }
    public void AddPair(string dataName, string jointName)
    {
        if(names == null) names = new List<JointName>();
        names.Add(new JointName { 
            nameInData = dataName, 
            robotJointName = jointName 
        });
    }
}

[Serializable]
public struct JointName
{
    public string nameInData;
    public string robotJointName;
}