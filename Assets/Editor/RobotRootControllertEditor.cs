using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RobotRootController))]
public class RobotRootControllertEditor : UnityEditor.Editor
{

    public void OnEnable()
    {

    }
    public override void OnInspectorGUI()
    {
        // Draw the default inspector (fields, etc.)
        DrawDefaultInspector();

        // Reference to the target script
        RobotRootController myRobot = (RobotRootController)target;

        // Add a button below the default inspector
        if (GUILayout.Button("Run Script1"))
        {
            // Call the method when button is clicked
            myRobot.Scipt1();
        }

    }
}
