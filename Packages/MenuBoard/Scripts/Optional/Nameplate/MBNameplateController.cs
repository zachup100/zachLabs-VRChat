using System;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class MBNameplateController : UdonSharpBehaviour
{
    public MenuBoard Board;
    [Range(8,64)]
    public int MaxTextLength = 64;
    [Range(4,16)]
    public int UpdateRange = 8;
    // public bool HideNameplateForLocalPlayer = true;
    public bool HideNames = true;
    public string HiddenName = "Stranger";
    public bool HideTitles = true;
    public string HiddenTitle = "???";
    [Range(1,8)]
    public int RevealRange = 4;
    public GameObject NameplateTemplate;
    private MenuBoardNetworker Networker;
    private MenuBoardSettings Settings;
    private MenuBoardDebugger Debugger;
    private VRCPlayerApi LocalPlayer;

    void Start() {
        Debugger = Board.GetDebugger();
        Settings = Board.GetSettings();
        if (!Settings) { Debugger.Error(this, "Failed to get 'Settings' from 'Board'. This may result in future UdonBehavior halting or unintended behavior."); }
        Networker = Board.GetNetworker();
        if (!Networker) { Debugger.Error(this, "Failed to get 'Networker' from 'Board'. This may result in future UdonBehavior halting or unintended behavior."); }
        NameplateTemplate.SetActive(false);
        LocalPlayer = Networker.GetLocalPlayer();
    }

    public override void OnPlayerJoined(VRCPlayerApi RemotePlayer)
    {
        CreateNameplate(RemotePlayer);
        if (LocalPlayer == null) { LocalPlayer = Networker.GetLocalPlayer(); }
        if (RemotePlayer == LocalPlayer) { return; }
        MBNameplate ClientNameplate = GetNameplate(LocalPlayer);
        SendNameplateNameUpdate(ClientNameplate.GetCharacterName());
        SendNameplateTitleUpdate(ClientNameplate.GetTitle());
        Debugger.Info(this, "Sent late joiners nameplate changes");
    }

    public override void OnPlayerLeft(VRCPlayerApi RemotePlayer)
    {
        MBNameplate Nameplate = GetNameplateById(RemotePlayer.playerId);
        if (!Nameplate) { return; }
        Destroy(Nameplate);
    }

    public MBNameplate CreateNameplate(VRCPlayerApi RemotePlayer)
    {
        GameObject Nameplate = Instantiate(NameplateTemplate, transform);
        MBNameplate Component = Nameplate.GetComponent<MBNameplate>();
        Component.Assign(RemotePlayer);
        Nameplate.name = $"{RemotePlayer.playerId}";
        Nameplate.SetActive(true);
        return Component;
    }

    public MBNameplate GetNameplate(VRCPlayerApi RemotePlayer)
    {
        foreach (Transform nameplate in transform)
        {
            MBNameplate Nameplate = nameplate.GetComponent<MBNameplate>();
            if (Nameplate == null || Nameplate.GetPlayer() == null) { continue; }
            if (Nameplate.GetPlayer() == RemotePlayer) { return Nameplate; }
        }
        return null;
    }

    public MBNameplate GetNameplateById(int PlayerId)
    {
        foreach (Transform nameplate in transform)
        {
            MBNameplate Nameplate = nameplate.GetComponent<MBNameplate>();
            if (Nameplate == null || Nameplate.GetPlayerId() <= 0) { continue; }
            if (Nameplate.GetPlayerId() == PlayerId) { return Nameplate; }
        }
        return null;
    }

    void Update()
    {
        foreach (Transform nameplate in transform)
        {
            MBNameplate Nameplate = nameplate.GetComponent<MBNameplate>();
            if (Nameplate == null) { continue; }
            VRCPlayerApi RemotePlayer = Nameplate.GetPlayer();
            if (RemotePlayer == null || LocalPlayer == null) { continue; }
            if (!Settings.clientShowOtherNameplate) { Nameplate.SetActive(false); continue; }

            if (RemotePlayer != LocalPlayer) 
                { Nameplate.SetActive((LocalPlayer.GetPosition() - RemotePlayer.GetPosition()).magnitude < UpdateRange); }
            else
                { Nameplate.SetActive(Settings.clientShowOwnNameplate); }

            if (!Nameplate.IsActive()) { continue; }
            VRCPlayerApi.TrackingData TrackingData = RemotePlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
            VRCPlayerApi.TrackingData ClientTrackingData = LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
            Vector3 Position = TrackingData.position + new Vector3(0, 0.5f, 0);
            Quaternion Rotation = Quaternion.LookRotation(Position - ClientTrackingData.position);
            nameplate.SetPositionAndRotation(Position, Rotation);
        }
    }

    public void SendNameplateNameUpdate(string CharacterName) { SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_nameplate_name_updated), CharacterName); }
    public void SendNameplateTitleUpdate(string Title) { SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_nameplate_title_updated), Title); }
    public void RevealCharacterName() { SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_nameplate_revealed)); }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_nameplate_name_updated(string CharacterName)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        MBNameplate Nameplate = GetNameplate(RemotePlayer);
        if (Nameplate == null || !Nameplate.IsActive()) { return; }
        Nameplate.SetCharacterName(CharacterName);
        Nameplate.UpdateNameplate();
        return;
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_nameplate_title_updated(string Title)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        MBNameplate Nameplate = GetNameplate(RemotePlayer);
        if (Nameplate == null || !Nameplate.IsActive()) { return; }
        Nameplate.SetTitle(Title);
        Nameplate.UpdateNameplate();
        return;
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_nameplate_revealed()
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        VRCPlayerApi LocalPlayer = Networker.GetLocalPlayer();

        if ((RemotePlayer.GetPosition() - LocalPlayer.GetPosition()).magnitude > RevealRange) { return; }
        MBNameplate Nameplate = GetNameplate(RemotePlayer);
        if (Nameplate == null || !Nameplate.IsActive()) { return; }
        Nameplate.SetRevealed(true);
        return;
    }

}
