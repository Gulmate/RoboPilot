using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CSVPlayer))]
public class CSVPlayerEditor : UnityEditor.Editor
{

    public void OnEnable()
    {

    }
    public override void OnInspectorGUI()
    {
        // Draw the default inspector (fields, etc.)
        DrawDefaultInspector();

        // Reference to the target script
        CSVPlayer palyer = (CSVPlayer)target;

        // Add a button below the default inspector
        if (GUILayout.Button("Play Back", GUILayout.Height(30)))
        {
            // Call the method when button is clicked
            palyer.PlayBack();
        }

        // Start horizontal layout 
        GUILayout.BeginHorizontal();

        // First button
        if (GUILayout.Button("Resume", GUILayout.Height(30)))
        {
            palyer.Resume();
        }

        // Second button
        if (GUILayout.Button("Pause", GUILayout.Height(30)))
        {
            palyer.Pause();
        }

        // End horizontal layout
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Read CSV", GUILayout.Height(30)))
        {
            // Call the method when button is clicked
            palyer.ReadIn();
        }


        if (GUILayout.Button("Reset", GUILayout.Height(30)))
        {
            // Call the method when button is clicked
            palyer.ResetRobot();
        }
    }
}
