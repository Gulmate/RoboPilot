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
    public void ResetJoint()
    {
        transform.localPosition = initialLocalPosition;
        transform.localRotation = initialLocalRotation;
    }
    public void RotateJointDeg(float angle)
    {
        transform.localRotation =
            initialLocalRotation *
            Quaternion.AngleAxis(
                angle,
                axisLocal);
    }
    public void RotateJointRad(float angleRad)
    {
        RotateJointDeg(angleRad * Mathf.Rad2Deg);
    }
    public float GetJointAngleDeg()
    {
        if (axisLocal == Vector3.zero || jointType != JointType.Revolute)
            return 0f;

        Quaternion relativeRotation =
            Quaternion.Inverse(initialLocalRotation) *
            transform.localRotation;

        relativeRotation.ToAngleAxis(out float angle, out Vector3 rotationAxis);

        float signedAngle = Vector3.Dot(rotationAxis, axisLocal.normalized) >= 0f
            ? angle
            : -angle;

        if (signedAngle > 180f)
            signedAngle -= 360f;

        return signedAngle;
    }
    public float GetJointAngleRad()
    {
        return GetJointAngleDeg() * Mathf.Deg2Rad;
    }
}
public enum JointType
{
    Fixed,
    Revolute,
    Unknown
}