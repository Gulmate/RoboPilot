using System;
using System.Collections.Generic;
using Unity.Robotics.UrdfImporter;
using UnityEngine;
using UnityEngine.UIElements;

public class RobotRootController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Scipt1()
    {
        /*
        foreach (var abody in GetComponentsInChildren<ArticulationBody>())
        {
            var go = abody.gameObject; var joint = go.GetComponent<RobotJoint>();
            if (joint != null)
            {
                joint.initialLocalPosition = go.transform.localPosition;
                joint.initialLocalRotation = go.transform.localRotation;
            }
        }*/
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
        foreach (var joint in GetComponentsInChildren<RobotJoint>())
        {
            if (joint.jointName.Equals(jointName)) { return joint; }
        }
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
        foreach (var joint in GetComponentsInChildren<RobotJoint>())
        {
            if (joint.jointType != JointType.Fixed)
            {
                nameAnglesPair.Add(joint.jointName, joint.GetJointAngleDeg());
            }
        }
        return nameAnglesPair;
    }
    public Dictionary<string, float> GetNamesWithRotationAnglesRad()
    {
        Dictionary<string, float> nameAnglesPair = new Dictionary<string, float>();
        foreach (var joint in GetComponentsInChildren<RobotJoint>())
        {
            if (joint.jointType != JointType.Fixed)
            {
                nameAnglesPair.Add(joint.jointName, joint.GetJointAngleRad());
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
    public void Scipt2()
    {
        // Original Script 1 
        /*
        Debug.Log("Script1 begin");
        int i = 0;
        foreach(var abody in GetComponentsInChildren<ArticulationBody>()){
            var go = abody.gameObject; 
            //Link 
            var link = go.GetComponent<RobotLink>();
            if (link == null)
            {
                link = go.AddComponent<RobotLink>();
            }

            link.linkName = go.name;

            link.mass = abody.mass;
            link.centerOfMass = abody.centerOfMass;

            link.InertiaTensor = abody.inertiaTensor;
            link.InertiaTensorRotation = abody.inertiaTensorRotation;

            Debug.Log(link.linkName);

            //Joint
            var joint = go.GetComponent<RobotJoint>();
            if (joint == null)
            {
                joint = go.AddComponent<RobotJoint>();
            }
            var urdfJoint = go.GetComponent<UrdfJoint>();

            if (urdfJoint != null)
            {
                joint.jointName = urdfJoint.jointName;
        
                joint.initialLocalPosition = go.transform.localPosition;
                joint.initialLocalRotation = go.transform.localRotation;
                switch (urdfJoint.JointType)
                {
                    case UrdfJoint.JointTypes.Fixed:
                        joint.jointType = JointType.Fixed; break;
                    case UrdfJoint.JointTypes.Revolute:
                    case UrdfJoint.JointTypes.Continuous:
                        joint.jointType = JointType.Revolute; break;
                    default:
                        joint.jointType = JointType.Unknown; break;
                }

                if (joint.jointType == JointType.Revolute){

                    joint.axisLocal =
                        abody.anchorRotation * Vector3.right;

                    joint.anchorRotation = abody.anchorRotation;

                    joint.lowerLimitDeg = abody.xDrive.lowerLimit;

                    joint.upperLimitDeg = abody.xDrive.upperLimit;

                    joint.forceLimitOrEffort = abody.xDrive.forceLimit;

                }
                Debug.Log(joint.jointName);

            }
            Debug.Log("Done: "+i);

            i++;
        }
        Debug.Log("Done");
        */
    }
}
/*
 * URDF JOINT
 * X Y Z
 * UNITY
 * Y Z X
 * URDF AXIS
 * X Y Z
 * UNITY Rotation
 * - X -
 */

