using System;
using System.Collections.Generic;
using Unity.Robotics.UrdfImporter;
using UnityEngine;
using UnityEngine.UIElements;

public class RobotRootController : MonoBehaviour
{
    private readonly Dictionary<string, RobotJoint> jointsByName = new Dictionary<string, RobotJoint>();
    void Awake()
    {
        DiscoverJoints();
    }

    public void RotateJointRad(string jointName,float angleRad)
    {
        var joint = FindJoint(jointName);
        if (joint != null)
        {
            joint.RotateJointRad(angleRad);
        }

    }
    public void RotateJointDeg(string jointName, float angle)
    {
        var joint = FindJoint(jointName);
        if (joint != null)
        {
            joint.RotateJointDeg(angle);
        }
    }
    public RobotJoint FindJoint(string jointName)
    {
        if (jointsByName.Count == 0)
            DiscoverJoints();
        
        if (jointsByName.TryGetValue(jointName, out var joint))
            return joint;

        Debug.LogWarning("Joint not found: "+jointName);
        return null;
    }
    public float GetRotationAngleDeg(string jointName)
    {
        var joint = FindJoint(jointName);
        if(joint != null)
        {
            return joint.GetJointAngleDeg();
        }
        return 0.0f;
    }
    public float GetRotationAngleRad(string jointName)
    {
        var joint = FindJoint(jointName);
        if (joint != null)
        {
            return joint.GetJointAngleRad();
        }
        return 0.0f;
    }

    public Dictionary<string,float> GetNamesWithRotationAnglesDeg()
    {
        Dictionary<string, float> nameAnglesPair = new Dictionary<string, float>();

        if (jointsByName.Count == 0) 
            DiscoverJoints();

        foreach (var (jointName,joint) in jointsByName)
        {
            if (joint.jointType != JointType.Fixed)
            {
                nameAnglesPair.Add(jointName, joint.GetJointAngleDeg());
            }
        }
        return nameAnglesPair;
    }
    public Dictionary<string, float> GetNamesWithRotationAnglesRad()
    {
        Dictionary<string, float> nameAnglesPair = new Dictionary<string, float>();
        
        if (jointsByName.Count == 0) 
            DiscoverJoints();

        foreach (var (jointName,joint) in jointsByName)
        {
            if (joint.jointType != JointType.Fixed)
            {
                nameAnglesPair.Add(jointName, joint.GetJointAngleRad());
            }
        }
        return nameAnglesPair;
    }

    public void ResetRobot()
    {
        foreach(var joint in GetComponentsInChildren<RobotJoint>())
        {
            joint.ResetJoint();
        }
    }
    public void DiscoverJoints()
    {
        foreach (var joint in GetComponentsInChildren<RobotJoint>())
        {
            if (!jointsByName.ContainsKey(joint.jointName))
                jointsByName.Add(joint.jointName, joint);
        }
    }
}

