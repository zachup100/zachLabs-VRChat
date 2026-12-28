using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(NotesController))]
public class NotesControllerEditor : Editor
{

    private bool generalFoldout = false;
    private bool objectsFoldout = false;
    private bool persistanceFoldout = false;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        NotesController script = (NotesController)target;

        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.Board)));
        
        generalFoldout = EditorGUILayout.Foldout(generalFoldout, "[ General ]");
        
        if (generalFoldout)
        {
            DrawPropertyWithReset(nameof(script.MinimumFontSize), 8);
            DrawPropertyWithReset(nameof(script.MaximumFontSize), 96);
            if (script.MaximumFontSize <= 32)
            {
                EditorGUILayout.HelpBox("Setting the maximum font size to 32 or lower, the text may become harder to see for Players in VR.", MessageType.Info);
            }
            DrawPropertyWithReset(nameof(script.FontExtraIncreaseAmount), 5);
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.NotePages)));
            if (script.NotePages.Length == 0 || script.NotePages[0] == null)
            {
                EditorGUILayout.HelpBox("Expecting atleast 1 NotesPageHelper component at List Index 0!", MessageType.Error);
            }
        }

        persistanceFoldout = EditorGUILayout.Foldout(persistanceFoldout, "[ Persistance ]");

        if (persistanceFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.EnablePersistance)));
            if (!script.EnablePersistance)
            {
                EditorGUILayout.HelpBox("Persistance is not enabled. Player's notes will not save when they leave the instance or if they click the Save button.", MessageType.Info);
            }
            else
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.PersistenceId)));
            }
        }

        objectsFoldout = EditorGUILayout.Foldout(objectsFoldout, "[ Objects ]");

        if (objectsFoldout)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.NoteBodyPlaceholder)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.NoteBodyContent)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.NoteInputField)));
            if (script.NoteBodyPlaceholder == null || script.NoteBodyContent == null || script.NoteInputField == null)
            {
                EditorGUILayout.HelpBox("\"Note Label Placeholder\", \"Note Label\", and \"Note Input Field\" are all required to function.", MessageType.Error);
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.FontSizeLabel)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.ClearContentMenu)));
            if (script.ClearContentMenu == null)
            {
                EditorGUILayout.HelpBox("\"Clear Field Menu\" is not defined. Notes will clear without confirmation.", MessageType.Warning);
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.SwitchNoteMenu)));
            if (script.SwitchNoteMenu == null)
            {
                EditorGUILayout.HelpBox("\"Switch Note Menu\" is not defined. Notes will switch without confirmation.", MessageType.Warning);
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.SaveButton)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.SaveLabel)));
            if (script.SaveButton == null || script.SaveLabel == null)
            {
                EditorGUILayout.HelpBox("Without either \"Save Button\" or \"Save Label\", there will not be any indication of player notes being saved.", MessageType.Warning);
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(script.CurrentNoteLabel)));
        }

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
