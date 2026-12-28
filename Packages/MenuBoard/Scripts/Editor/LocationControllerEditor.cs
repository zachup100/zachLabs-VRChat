using UnityEditor;

[CustomEditor(typeof(LocationController))]
public class LocationControllerEditor : Editor
{

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        LocationController script = (LocationController)target;

        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Board)));
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.LocationType)));
        if (script.LocationType == MB_LocationType.GameObject)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.ObjectLocation)));
            if (script.ObjectLocation == null)
            {
                EditorGUILayout.HelpBox("No GameObject set. Teleporting to this location will not work!", MessageType.Error);
            }
        }
        else if (script.LocationType == MB_LocationType.Transform)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.TransformLocation)));
            if (script.TransformLocation == null)
            {
                EditorGUILayout.HelpBox("No Transform set. This will teleport the client to (0, 0, 0) instead.", MessageType.Warning);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}
