using UnityEngine;
using System;
using Unity.Robotics.UrdfImporter;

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
        RotateJointDeg(jointName, angleRad * Mathf.Rad2Deg);

    }
    public void RotateJointDeg(string jointName, float angle)
    {
        var joint = FindJoint(jointName);
        if (joint != null)
        {
            joint.transform.localRotation =
                joint.initialLocalRotation *
                Quaternion.AngleAxis(
                    angle,
                    joint.axisLocal);
        }
    }
    public RobotJoint FindJoint(string jointName)
    {
        foreach (var joint in GetComponentsInChildren<RobotJoint>())
        {
            if (joint.jointName.Equals(jointName)) { return joint; }
            var name = jointName.ToLower().Replace(" ", "_").Trim();
            if(!name.Contains("_joint")) 
                name+="_joint";
            if (joint.jointName.Equals(name)) { return joint; }
        }
        Debug.LogWarning("Joint not found: "+jointName);
        return null;
    }

    public void ResetRobot()
    {
        foreach(var joint in GetComponentsInChildren<RobotJoint>())
        {
            var go = joint.gameObject;
            go.transform.localPosition = joint.initialLocalPosition;
            go.transform.localRotation = joint.initialLocalRotation;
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

