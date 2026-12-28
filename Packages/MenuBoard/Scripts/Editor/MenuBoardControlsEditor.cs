using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(MenuBoardControls))]
public class MenuBoardControlsEditor : Editor
{

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        MenuBoardControls script = (MenuBoardControls)target;
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Board)));
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Settings)));

        if (script.Board && script.Settings)
        {
            MenuBoardSettings settings = script.Settings;
            SerializedObject settingsObject = new SerializedObject(settings);
            settingsObject.Update();
            
            EditorGUILayout.Space(10);

            // PC CONTROLS
            EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.PCKeyCode)), new GUIContent("First Keybind"));
            if (settings.PCKeyCode != MB_PCKeyCode.None)
            {
                EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.PCKeyCode2)), new GUIContent("Second Keybind"));
                if (settings.PCKeyCode2 == settings.PCKeyCode)
                {
                    EditorGUILayout.HelpBox("Second Keybind is set to the same value as First Keybind. This may have unintended side effects.", MessageType.Info);
                }
                else if (settings.PCKeyCode2 == MB_PCKeyCode.None)
                {
                    EditorGUILayout.HelpBox("While the Second Keybind is optional, Desktop users may accidently trigger the menu based on the Keybind set.", MessageType.Info);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("First Keybind is set to None. This will prevent Desktop users from ever opening the board.", MessageType.Warning);
            }

            // VR CONTROLS
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("[ First VR Keybind ]");

            EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRKeyCode)), new GUIContent("Keybind"));
            if (settings.VRKeyCode != MB_VRKeyCode.None)
            {
                if (script.IsThumbstickHorizontal(settings.VRKeyCode))
                {
                    EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRDirectionH)), new GUIContent("Direction"));
                }
                else if (script.IsThumbstickVertical(settings.VRKeyCode))
                {
                    EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRDirectionV)), new GUIContent("Direction"));
                }

                if (script.IsWeighted(settings.VRKeyCode))
                {
                    EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRControlWeight)), new GUIContent("Weight"));
                }

                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField("[ Second VR Keybind ]");
                EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRKeyCode2)), new GUIContent("Keybind"));
                if (settings.VRKeyCode2 != MB_VRKeyCode.None)
                {
                    if (settings.VRKeyCode2 == settings.VRKeyCode)
                    {
                        EditorGUILayout.HelpBox("Second Keybind is set to the same value as First Keybind. This may have unintended side effects.", MessageType.Info);
                    }

                    if (script.IsThumbstickHorizontal(settings.VRKeyCode2))
                    {
                        EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRDirectionH2)), new GUIContent("Direction"));
                    }
                    else if (script.IsThumbstickVertical(settings.VRKeyCode2))
                    {
                        EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRDirectionV2)), new GUIContent("Direction"));
                    }

                    if (script.IsWeighted(settings.VRKeyCode2))
                    {
                        EditorGUILayout.PropertyField(settingsObject.FindProperty(nameof(settings.VRControlWeight2)), new GUIContent("Weight"));
                    }
                }
                else
                {
                    EditorGUILayout.HelpBox("While the Second Keybind is optional, VR users may accidently trigger the menu based on the Keybind set.", MessageType.Info);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Keybind is set to None. This will prevent VR users from ever opening the board.", MessageType.Warning);
            }


            settingsObject.ApplyModifiedProperties();
        }
        else
        {
            EditorGUILayout.HelpBox("Missing Variables required for MenuBoard Controls to work.", MessageType.Error);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
