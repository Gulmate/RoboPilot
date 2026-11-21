using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RobotRotationUIScript : SwitchUIBse
{
    //X
    [SerializeField] TMP_Text xValue;
    [SerializeField] Button increaseX;
    [SerializeField] Button decreaseX;
    //Y
    [SerializeField] TMP_Text yValue;
    [SerializeField] Button increaseY;
    [SerializeField] Button decreaseY;
    //Z
    [SerializeField] TMP_Text zValue;
    [SerializeField] Button increaseZ;
    [SerializeField] Button decreaseZ;

    [SerializeField] Button done;

    [SerializeField]public GameObject robotBase;

    [SerializeField] public float scale = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (done != null)
        {
            done.onClick.AddListener(()=>OnSwitchUIWithRemove?.Invoke());

            increaseX.onClick.AddListener(() => RotateRobot(ChangeType.Increase, CoordinateType.X));
            decreaseX.onClick.AddListener(() => RotateRobot(ChangeType.Decrease, CoordinateType.X));

            increaseY.onClick.AddListener(() => RotateRobot(ChangeType.Increase, CoordinateType.Y));
            decreaseY.onClick.AddListener(() => RotateRobot(ChangeType.Decrease, CoordinateType.Y));

            increaseZ.onClick.AddListener(() => RotateRobot(ChangeType.Increase, CoordinateType.Z));
            decreaseZ.onClick.AddListener(() => RotateRobot(ChangeType.Decrease, CoordinateType.Z));
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (robotBase != null)
        {
            Vector3 eulerAngles = robotBase.transform.localEulerAngles;
            xValue.text = eulerAngles.x.ToString();
            yValue.text = eulerAngles.y.ToString();
            zValue.text = eulerAngles.z.ToString();
        }
    }
    private void RotateRobot(ChangeType change, CoordinateType coordinateType)
    {
        if (robotBase != null)
        {
            float changeValue = MathF.Abs(scale) * ((change == ChangeType.Increase) ? 1 : -1);
            Vector3 eulerAngles = robotBase.transform.localEulerAngles;

            switch (coordinateType)
            {
                case CoordinateType.X:
                    eulerAngles.x += changeValue;
                    break;
                case CoordinateType.Y:
                    eulerAngles.y += changeValue;
                    break;
                case CoordinateType.Z:
                    eulerAngles.z += changeValue;
                    break;
            }

            robotBase.transform.localEulerAngles = eulerAngles;
        }
    }
    private enum ChangeType
    {
        Increase,
        Decrease,
    }
    private enum CoordinateType
    {
        X, Y, Z
    }

    public void SetRobot(GameObject newRobotBase)
    {
        this.robotBase = newRobotBase;

    }
}
