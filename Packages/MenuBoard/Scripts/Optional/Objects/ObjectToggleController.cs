using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ObjectToggleController : UdonSharpBehaviour
{
    public MenuBoard Board;
    public TMP_Text ToggleLabel;
    public GameObject TargetObject;
    private MenuBoardNetworker Networker;
    private MenuBoardDebugger Debugger;
    private MenuBoardSettings Settings;
    private TMP_Text VisibleLabel;
    private VRCPlayerApi LocalPlayer;
    private GameObject self;

    void Start() {
        self = gameObject;
        if (!Board) { Debug.LogError($"<color=#ff5947>[{self.name}] Property 'Board' is not assigned. This may result in future UdonBehavior halting or unintended behavior.</color>"); return; }
        Debugger = Board.GetDebugger();

        Networker = Board.GetNetworker();
        if (!Networker) { Debugger.Error(this, "Failed to get 'Networker' from 'Board'. This may result in future UdonBehavior halting or unintended behavior."); }

        Settings = Board.GetSettings();
        if (!Settings) { Debugger.Error(this, "Failed to get 'Settings' from 'Board'. This may result in future UdonBehavior halting or unintended behavior."); }
        if (!TargetObject) { Debugger.Error(this, "Property 'TargetObject' is not assigned. This ObjectToggleController will not work."); return; }

        LocalPlayer = Networker.GetLocalPlayer();
        UpdateIcon(TargetObject.activeSelf);
    }

    public void Summon()
    {
        if (!TargetObject) { Debugger.Error(this, $"Attempted to summon an object, but 'TargetObject' for '{self.name}' is null!"); return; }
        Networking.SetOwner(LocalPlayer, TargetObject);
        if (!TargetObject.activeSelf) { Toggle(); }
        VRCPlayerApi.TrackingData trackingData = Networking.LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
        Vector3 Position = trackingData.position + trackingData.rotation * Vector3.forward * 2f;
        Quaternion Rotation = Quaternion.LookRotation(Position - trackingData.position);
        TargetObject.transform.SetPositionAndRotation(Position, Rotation);
    }

    public void Toggle()
    {
        if (!TargetObject) { Debugger.Error(this, $"Attempted to toggle an object, but 'TargetObject' for '{self.name}' is null!"); return; }
        Networking.SetOwner(LocalPlayer, TargetObject);
        bool newState = !TargetObject.activeSelf;
        Networker.UpdateObjectVisibleState(TargetObject, newState);
        if (Settings && Settings.clientCloseButtonInteract) { Board.HideMenu(); }
        UpdateIcon(newState);
        Debugger.Info(this, $"Object '{TargetObject.name}' was toggled. New active state: {newState}");
    }

    public void UpdateIcon(bool currentState)
    {
        if (!VisibleLabel) { return; }
        VisibleLabel.text = currentState ? "Hide" : "Show";
    }
}
