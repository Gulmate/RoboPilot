using System.Collections.Generic;
using UnityEngine;

public class OffsetCalculator : MonoBehaviour
{
    [SerializeField] private GameObject leftWrist;

    [SerializeField] private GameObject rightWrist;

    [SerializeField] private GameObject robotBase;

    [SerializeField] private GameObject origin;

    [SerializeField] private RobotCommunication robotCommunication;

    public Vector3 offsetPositionOriginBase;
    public Vector3 offsetPositionLeftBase;
    public Vector3 offsetPositionRightBase;

    bool isConnectedToServer = false;

    private float sendInterval = 1.0f;
    private float timer = 0f;

    List<JsonMessage> poses;

    void Start()
    {
        robotCommunication.connectedToServer += (sender, args) =>
        {
            isConnectedToServer = true;
        };

        robotCommunication.disconnectedFromServer += (sender, args) =>
        {
            isConnectedToServer = false;
        };
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= sendInterval && isConnectedToServer)
        {
            timer = 0f;
            offsetPositionOriginBase = robotBase.transform.InverseTransformPoint(origin.transform.position);

            var offsetOriginLeft = origin.transform.InverseTransformPoint(leftWrist.transform.position);
            var offsetOriginRight = origin.transform.InverseTransformPoint(rightWrist.transform.position);

            Quaternion rigRotationInBase = Quaternion.Inverse(robotBase.transform.rotation) * origin.transform.rotation;

            offsetPositionLeftBase = offsetPositionOriginBase + (rigRotationInBase * offsetOriginLeft);
            offsetPositionRightBase = offsetPositionOriginBase + (rigRotationInBase * offsetOriginRight);

            Quaternion leftControllerRotationInRig = Quaternion.Inverse(origin.transform.rotation) * leftWrist.transform.rotation;
            Quaternion rightControllerRotationInRig = Quaternion.Inverse(origin.transform.rotation) * rightWrist.transform.rotation;

            Quaternion leftQuaternionOffsetBase = rigRotationInBase * leftControllerRotationInRig;
            Quaternion rightQuaternionOffsetBase = rigRotationInBase * rightControllerRotationInRig;

            sendOffsets(offsetPositionLeftBase, offsetPositionRightBase, leftQuaternionOffsetBase, rightQuaternionOffsetBase);
        }
    }

    async void sendOffsets(Vector3 leftWristOffset, Vector3 rightWristOffset, Quaternion leftQuaternionOffset, Quaternion rightQuaternionOffset)
    {
        PoseJson leftPose = new PoseJson()
        {
            position = new float[] { leftWristOffset.x, leftWristOffset.y, leftWristOffset.z },
            quaternion = new float[] { leftQuaternionOffset.x, leftQuaternionOffset.y, leftQuaternionOffset.z, leftQuaternionOffset.w }
        };
        PoseJson rightPose = new PoseJson()
        {
            position = new float[] { rightWristOffset.x, rightWristOffset.y, rightWristOffset.z },
            quaternion = new float[] { rightQuaternionOffset.x, rightQuaternionOffset.y, rightQuaternionOffset.z, rightQuaternionOffset.w }
        };

        await robotCommunication.SendMessage(leftPose, rightPose);

    }
}