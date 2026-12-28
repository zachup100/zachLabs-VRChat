using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ObjectAnimationController))]
public class ObjectAnimationControllerEditor : Editor
{

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        ObjectAnimationController script = (ObjectAnimationController)target;

        EditorGUILayout.PropertyField(serializedObject.FindProperty("board"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("targetProp"));

        if (script.targetProp)
        {
            Animator animator = script.targetProp.GetComponent<Animator>();
            if (animator)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("playbackSpeed"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("track"));
                if (script.track.Length == 0)
                {
                    EditorGUILayout.HelpBox("You must a define a track name. Otherwise, your animation clip will not run.", MessageType.Error);
                }
            }
            else
            {
                EditorGUILayout.HelpBox(string.Format("'{0}' does not have an Animator component.", script.targetProp.name), MessageType.Error);
            }
        }
        else
        {
            EditorGUILayout.HelpBox("No object set", MessageType.Warning);
        }

        

        serializedObject.ApplyModifiedProperties();
    }
}
