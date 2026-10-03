using UnityEngine;

public class RobotJoint : MonoBehaviour
{
    public string jointName;
    public JointType jointType;
    public Vector3 axisLocal;
    public Quaternion anchorRotation;
    public Quaternion initialLocalRotation;
    public Vector3 initialLocalPosition;


    public float lowerLimitDeg;
    public float upperLimitDeg;

    // Can be usefull in future:
    public float forceLimitOrEffort;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
public enum JointType
{
    Fixed,
    Revolute,
    Unknown
}