using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RobotRotationUIScript : SwitchUIBse
{
    //X
    [SerializeField] TMP_Text xValue;
    [SerializeField] Slider sliderX;
    //Y
    [SerializeField] TMP_Text yValue;
    [SerializeField] Slider sliderY;
    //Z
    [SerializeField] TMP_Text zValue;
    [SerializeField] Slider sliderZ;

    [SerializeField] Button done;

    [SerializeField]public GameObject robotBase;

    Vector3 targetVector;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (done != null)
        {
            done.onClick.AddListener(()=>OnSwitchUIWithRemove?.Invoke());
        }

        SetSlider(sliderX, CoordinateType.X);
        SetSlider(sliderY, CoordinateType.Y);
        SetSlider(sliderZ, CoordinateType.Z);
    }

    // Update is called once per frame
    void Update()
    {
        if (robotBase != null)
        {
            Vector3 eulerAngles = robotBase.transform.localEulerAngles;
            xValue.text = Math.Round(eulerAngles.x).ToString();
            yValue.text = Math.Round(eulerAngles.y).ToString();
            zValue.text = Math.Round(eulerAngles.z).ToString();

            sliderX.SetValueWithoutNotify(targetVector.x);
            sliderY.SetValueWithoutNotify(targetVector.y);
            sliderZ.SetValueWithoutNotify(targetVector.z);
        }
    }

    private void SetSlider(Slider slider, CoordinateType coordinateType)
    {
        if (slider == null)
            return;

        slider.wholeNumbers = true;
        slider.minValue = 0;
        slider.maxValue = 360;
        slider.onValueChanged.AddListener((newValue)=>RotateRobot((float)Math.Round(newValue, 2), coordinateType));
    }

    private void RotateRobot(float newValue,  CoordinateType coordinateType)
    {
        if(robotBase ==  null)
            return;


        switch (coordinateType)
        {
            case CoordinateType.X:
                targetVector.x = newValue;
                break;
            case CoordinateType.Y:
                targetVector.y = newValue;
                break;
            case CoordinateType.Z:
                targetVector.z = newValue;
                break;
        }

        robotBase.transform.localEulerAngles = targetVector;
    }
    private enum CoordinateType
    {
        X, Y, Z
    }

    public void SetRobot(GameObject newRobotBase)
    {
        this.robotBase = newRobotBase;
        targetVector= newRobotBase.transform.localEulerAngles;
    }
}
