using UnityEditor;
using VRC.SDK3.Components;

[CustomEditor(typeof(ObjectToggleController))]
public class ObjectToggleControllerEditor : Editor
{

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        ObjectToggleController script = (ObjectToggleController)target;

        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Board)));
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.ToggleLabel)));
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.TargetObject)));
        if (script.TargetObject == null)
        {
            EditorGUILayout.HelpBox("TargetObject is not assigned.", MessageType.Error);
        }
        else
        {
            VRCObjectSync ObjectSync = script.TargetObject.GetComponent<VRCObjectSync>();
            if (ObjectSync == null)
            {
                EditorGUILayout.HelpBox("TargetObject does not have VRChat's VRCObjectSync component. Summoning this prop will only show up for the LocalPlayer.", MessageType.Warning);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}