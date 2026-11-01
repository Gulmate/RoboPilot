using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RobotStateSaver))]
public class RobotStateSaverEditor : UnityEditor.Editor
{

    public void OnEnable()
    {

    }
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RobotStateSaver saver = (RobotStateSaver)target;

        if (GUILayout.Button("SaveState"))
        {
            saver.SaveCurrentStateToJson();
        }

    }
}
