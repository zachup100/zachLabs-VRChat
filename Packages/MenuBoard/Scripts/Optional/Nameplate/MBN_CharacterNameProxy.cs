using TMPro;
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MBN_CharacterNameProxy : UdonSharpBehaviour
{
    public MBNameplateController Controller;
    public TMP_InputField InputField;
    private bool _Ready = false;

    void Start()
    {
        if (!Controller) { Debug.LogError($"<color=#ff5947>[{gameObject.name}] Property 'Controller' is not assigned. This may result in future UdonBehavior halting or unintended behavior.</color>"); }
        if (!InputField) { Debug.LogError($"<color=#ff5947>[{gameObject.name}] Property 'InputField' is not assigned. This may result in future UdonBehavior halting or unintended behavior.</color>"); }
        _Ready = Controller && InputField;
    }

    public void OnClicked()
    {
        if (!_Ready) { return; }
        Controller.SendNameplateNameUpdate(InputField.text);
    }
}
