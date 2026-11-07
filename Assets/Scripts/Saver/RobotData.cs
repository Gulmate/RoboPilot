using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct RobotData
{
    public List<LinkData> links;
}

[Serializable]
public struct JointData
{
    public string jointName;
    public JointType jointType;
    public Vector3S axisLocal;
    public QuaternionS anchorRotation;
    public QuaternionS initialLocalRotation;
    public Vector3S initialLocalPosition;

}


[Serializable]
public struct LinkData
{
    public string parentName;
    public string linkName;
    public float mass;
    public Vector3S centerOfMass;
    public Vector3S InertiaTensor;
    public QuaternionS InertiaTensorRotation;
    public JointData jointData;

    public LinkData(RobotLink link)
    {
        var parentRL = link.transform.parent.GetComponent<RobotLink>();
        if (parentRL != null)
            parentName = parentRL.linkName;
        else
            parentName = "";
        linkName = link.linkName;
        mass = link.mass;
        centerOfMass = new Vector3S(link.centerOfMass);
        InertiaTensor = new Vector3S(link.InertiaTensor);
        InertiaTensorRotation = new QuaternionS(link.InertiaTensorRotation);
        var joint = link.GetComponent<RobotJoint>();
        if (joint != null)
        {
            jointData = new JointData
            {
                jointName = joint.jointName,
                jointType = joint.jointType,
                axisLocal = new Vector3S(joint.axisLocal),
                anchorRotation = new QuaternionS(joint.anchorRotation),
                initialLocalRotation = new QuaternionS(joint.initialLocalRotation),
                initialLocalPosition = new Vector3S(joint.initialLocalPosition)
            };
        }
        else
            jointData = new JointData{
                jointName = "",
                jointType = JointType.Unknown,
                axisLocal = new Vector3S(Vector3.zero),
                anchorRotation = new QuaternionS(0),
                initialLocalRotation = new QuaternionS(0),
                initialLocalPosition = new Vector3S(Vector3.zero)
                };
    }
}

[Serializable]
public struct Vector3S
{
    public float x, y, z;
    public Vector3S(Vector3 vector3)
    {
        this.x = vector3.x;
        this.y = vector3.y;
        this.z = vector3.z;
    }
    Vector3 GetVector3()
    {
        return new Vector3(x, y, z);
    }
}

[Serializable]
public struct QuaternionS
{
    public float w, x, y, z;
    public QuaternionS(Quaternion quaternion)
    {
        this.w = quaternion.w;
        this.x = quaternion.x;
        this.y = quaternion.y;
        this.z = quaternion.z;
    }
    public QuaternionS(int i)
    {
        w=0.0f; x=0.0f; y=0.0f; z=0.0f;
    }
    Quaternion GetQuaternion()
    {
        return new Quaternion(x, y, z, w);
    }
}