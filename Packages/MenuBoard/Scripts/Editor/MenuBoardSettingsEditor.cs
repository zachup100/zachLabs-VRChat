using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MenuBoardSettings))]
public class MenuBoardSettingsEditor : Editor
{
    private bool generalFoldout = false;
    private bool permissionsFoldout = false;
    private bool voiceLevelFoldout = false;
    private bool chatControlFoldout = false;
    private bool optionalFoldout = false;
    private bool clientFoldout = false;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        MenuBoardSettings script = (MenuBoardSettings)target;

        // GENERAL FOLDOUT
        generalFoldout = EditorGUILayout.Foldout(generalFoldout, "[ General ]");

        if (generalFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.MenuBoardName)));

            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.PlayerCountFormat)));
            if (script.PlayerCountFormat.Length == 0)
            {
                EditorGUILayout.HelpBox("Setting this to blank will have the Menu Board's Player Count to not appear!", MessageType.Info);
            }
            else if (!script.PlayerCountFormat.Contains("{0}", System.StringComparison.OrdinalIgnoreCase))
            {
                EditorGUILayout.HelpBox("This component is missing the replacement string character: '{0}'. Which will not display correctly!", MessageType.Warning);
            }

            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.InstanceMasterFormat)));
            if (script.InstanceMasterFormat.Length == 0)
            {
                EditorGUILayout.HelpBox("Setting this to blank will have the Menu Board's Player Count to not appear!", MessageType.Info);
            }
            else if (!script.InstanceMasterFormat.Contains("{0}", System.StringComparison.OrdinalIgnoreCase))
            {
                EditorGUILayout.HelpBox("This component is missing the replacement string character: '{0}'. Which will not display correctly!", MessageType.Warning);
            }

            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.DefaultMenu)));
            if (script.DefaultMenu == null)
            {
                EditorGUILayout.HelpBox("No Board set. This may result in unexpected behavior", MessageType.Warning);
            }
            
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.ScreenOverlay)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Spawnpoint)));
        }


        // VOICE LEVEL FOLDOUT
        voiceLevelFoldout = EditorGUILayout.Foldout(voiceLevelFoldout, "[ Voice Levels ]");
        
        if (voiceLevelFoldout)
        {
            DrawPropertyWithReset(nameof(script.VoiceLevelWhisper), 4);
            if (script.VoiceLevelWhisper <= 1) { EditorGUILayout.HelpBox("You may not be able to hear players with this low of a Whisper Level", MessageType.Error); }

            DrawPropertyWithReset(nameof(script.VoiceLevelNormal), 25);
            DrawPropertyWithReset(nameof(script.VoiceLevelShout), 40);
            DrawPropertyWithReset(nameof(script.VoiceLevelGlobal), 1000000);
        }


        // CHAT CONTROL FOLDOUT
        chatControlFoldout = EditorGUILayout.Foldout(chatControlFoldout, "[ Chat Control ]");
        
        if (chatControlFoldout)
        {
            DrawPropertyWithReset(nameof(script.EnableLocalChat), true);
            DrawPropertyWithReset(nameof(script.EnableStaffChat), true);
            DrawPropertyWithReset(nameof(script.MaxChatMessages), 120);
            DrawPropertyWithReset(nameof(script.MaxChatLength), 256);
            DrawPropertyWithReset(nameof(script.LocalChatRange), 28);
            DrawPropertyWithReset(nameof(script.PlayerChatFormat), "{DisplayName} <b><color=#3d3d3d>»</color></b> {Message}");
            DrawPropertyWithReset(nameof(script.LocalChatFormat), "[Local] {DisplayName} <b><color=#3d3d3d>»</color></b> {Message}");
            DrawPropertyWithReset(nameof(script.StaffChatFormat), "<b><color=#ff2b14>[Staff]</color> {DisplayName} <color=#3d3d3d>»</color></b> {Message}");
            DrawPropertyWithReset(nameof(script.SystemChatFormat), "<b><color=#ffae2d>System</color> <color=#3d3d3d>»</color></b> {Message}");
        }


        // PERMISSIONS FOLDOUT
        permissionsFoldout = EditorGUILayout.Foldout(permissionsFoldout, "[ Permissions ]");
        
        if (permissionsFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.EnablePermissions)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.TogglePermission)));
            
            if (script.EnablePermissions)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.PermittedUsers)));
            }
        }


        // OPTIONAL FOLDOUT
        optionalFoldout = EditorGUILayout.Foldout(optionalFoldout, "[ Optional ]");
        
        if (optionalFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.BoardTitleLabel)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.PlayerCountLabel)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.InstanceMasterLabel))); 
        }


        // CLIENT FOLDOUT
        clientFoldout = EditorGUILayout.Foldout(clientFoldout, "[ Client ]");
        
        if (clientFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.ClientSettingsPersist)));
            if (script.ClientSettingsPersist)
            {
                EditorGUILayout.HelpBox("These are runtime based settings, meant for in-game players.\nWith Client Settings Persist, players who've joined the world before will use the settings they had before using VRChat's PlayerData system.", MessageType.Warning);
            }
            else
            {
                EditorGUILayout.HelpBox("These are runtime based settings, meant for in-game players.\nWithout Client Settings Persist, players who join the instance will load these default settings and will not save across sessions.", MessageType.Info);
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientOverlayEnabled)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientAcceptRequests)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientNotificationSound)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientVoiceLevelOverlay)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientRequestsOverlay)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientAllowBringing)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientBoardPickup)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientKeepSidebar)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientKeepCurrentMenu)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientCloseButtonInteract)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientShowOtherNameplate)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.clientShowOwnNameplate)));
        }

        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Board)));
        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.SettingsListContent)));
        serializedObject.ApplyModifiedProperties();
    }

    private void DrawPropertyWithReset(string propertyName, object defaultValue)
    {
        SerializedProperty prop = serializedObject.FindProperty(propertyName);
        float height = EditorGUI.GetPropertyHeight(prop, true);
        Rect rect = EditorGUILayout.GetControlRect(true, height);

        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 1 && rect.Contains(e.mousePosition))
        {
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Copy"), false, () =>
            {
                switch (prop.propertyType)
                {
                    case SerializedPropertyType.String:
                        EditorGUIUtility.systemCopyBuffer = prop.stringValue;
                        break;
                    case SerializedPropertyType.Integer:
                        EditorGUIUtility.systemCopyBuffer = prop.intValue.ToString();
                        break;
                    case SerializedPropertyType.Float:
                        EditorGUIUtility.systemCopyBuffer = prop.floatValue.ToString();
                        break;
                    case SerializedPropertyType.Boolean:
                        EditorGUIUtility.systemCopyBuffer = prop.boolValue.ToString();
                        break;
                }
            });
            menu.AddItem(new GUIContent("Paste"), false, () =>
            {
                string clipboard = EditorGUIUtility.systemCopyBuffer;
                switch (prop.propertyType)
                {
                    case SerializedPropertyType.String:
                        prop.stringValue = clipboard;
                        break;
                    case SerializedPropertyType.Integer:
                        if (int.TryParse(clipboard, out int i)) prop.intValue = i;
                        break;
                    case SerializedPropertyType.Float:
                        if (float.TryParse(clipboard, out float f)) prop.floatValue = f;
                        break;
                    case SerializedPropertyType.Boolean:
                        if (bool.TryParse(clipboard, out bool b)) prop.boolValue = b;
                        break;
                }
                serializedObject.ApplyModifiedProperties();
            });

            menu.AddSeparator("");
            menu.AddItem(new GUIContent("Reset"), false, () =>
            {
                if (defaultValue is float f) prop.floatValue = f;
                if (defaultValue is string s) prop.stringValue = s;
                if (defaultValue is int i) prop.intValue = i;
                if (defaultValue is bool b) prop.boolValue = b;
                serializedObject.ApplyModifiedProperties();
            });

            menu.ShowAsContext();
            e.Use();
        }

        EditorGUI.PropertyField(rect, prop, true);
    }
}
