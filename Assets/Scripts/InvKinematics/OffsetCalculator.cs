using UnityEngine;

public class OffsetCalculator : MonoBehaviour
{
    [SerializeField] private Transform leftWrist;
    [SerializeField] private Transform rightWrist;

    [SerializeField] private Transform leftShoulder;
    [SerializeField] private Transform rightShoulder;

    [SerializeField] private Transform headset;

    [SerializeField] private Transform head;

    private Vector3 offsetLeftShoulder;
    private Vector3 offsetRightShoulder;

    private Quaternion rotateLeftShoulder;
    private Quaternion rotateRightShoulder;

    void Start()
    {

        offsetLeftShoulder = headset.InverseTransformPoint(leftShoulder.position);

        offsetRightShoulder = headset.InverseTransformPoint(rightShoulder.position);

        rotateLeftShoulder = Quaternion.Inverse(headset.rotation) * leftShoulder.rotation;

        rotateRightShoulder = Quaternion.Inverse(headset.rotation) * rightShoulder.rotation;


    }

    public JsonMessage CalculatePos()
    {
        Vector3 leftPosHead = headset.InverseTransformPoint(leftWrist.position);

        Vector3 rightPosHead = headset.InverseTransformPoint(rightWrist.position);

        Quaternion leftRotHead = Quaternion.Inverse(headset.rotation) * leftWrist.rotation;

        Quaternion rightRotHead = Quaternion.Inverse(headset.rotation) * rightWrist.rotation;

        Quaternion invLeft = Quaternion.Inverse(rotateLeftShoulder);
        Quaternion invRight = Quaternion.Inverse(rotateRightShoulder);

        Vector3 leftPosShoulder = leftPosHead - offsetLeftShoulder;
        Vector3 rightPosShoulder = rightPosHead - offsetRightShoulder;

        Quaternion leftRotShoulder = leftRotHead;
        Quaternion rightRotShoulder = rightRotHead;

        PoseJson leftPose = new PoseJson()
        {
            position = new float[] { leftPosShoulder.x, leftPosShoulder.y, leftPosShoulder.z },
            quaternion = new float[] { leftRotShoulder.x, leftRotShoulder.y, leftRotShoulder.z, leftRotShoulder.w }
        };
        PoseJson rightPose = new PoseJson()
        {
            position = new float[] { rightPosShoulder.x, rightPosShoulder.y, rightPosShoulder.z },
            quaternion = new float[] { rightRotShoulder.x, rightRotShoulder.y, rightRotShoulder.z, rightRotShoulder.w }
        };

       return new JsonMessage()
        {
            left_wrist_pose = leftPose,
            right_wrist_pose = rightPose
        };
    }


}