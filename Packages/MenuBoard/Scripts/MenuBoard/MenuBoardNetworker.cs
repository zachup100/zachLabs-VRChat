using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class MenuBoardNetworker : UdonSharpBehaviour
{
    public MenuBoard Board;
    public MB_VoiceLevel currentVoiceLevel = MB_VoiceLevel.Normal;
    private VRCPlayerApi LocalPlayer;
    private GameObject[] ObjectPool = new GameObject[0];
    public GameObject ObjectList;
    private MenuBoardSettings Settings;
    private MenuBoardDebugger Debugger;
    private MenuBoardUtilities Utilities;
    private GameObject self;

    void Start() {
        LocalPlayer = Networking.LocalPlayer;
        self = gameObject;

        if (!Board) { Debug.LogError($"<color=#ff5947>[{self.name}] Property 'Board' is not assigned. This may result in future UdonBehavior halting or unintended behavior.</color>"); return; }

        Debugger = Board.GetDebugger();
        Settings = Board.GetSettings();
        if (!Settings) { Debugger.Error(this, "Property 'Settings' is not assigned. This may result in future UdonBehavior halting or unintended behavior."); }
        Utilities = Board.GetUtilities();
        if (!Utilities) { Debugger.Error(this, "Property 'Utilities' is not assigned. This may result in future UdonBehavior halting or unintended behavior."); return; }

        if (ObjectList)
        {
            foreach (Transform child in ObjectList.transform)
            {
                ObjectToggleController toggle = child.GetComponent<ObjectToggleController>();
                ObjectAnimationController animation = child.GetComponent<ObjectAnimationController>();
                if (toggle && toggle.TargetObject) 
                {
                    RegisterProp(toggle.TargetObject);
                    continue;
                }
                if (animation && animation.targetProp) 
                {
                    RegisterProp(animation.targetProp);
                    continue;
                }
            }
        }

        Debugger.Info(this, "Successfully initialized");
    }

    public VRCPlayerApi GetLocalPlayer()
    {
        if (LocalPlayer == null || !LocalPlayer.IsValid()) { LocalPlayer = Networking.LocalPlayer; }
        return LocalPlayer;
    }

    public VRCPlayerApi[] GetPlayers()
    {
        int count = GetPlayerCount();
        int index = 0;
        VRCPlayerApi[] players = new VRCPlayerApi[count];
        foreach (VRCPlayerApi player in VRCPlayerApi.GetPlayers())
        {
            if (player != null && player.IsValid())
            {
                players[index] = player;
                index++;
            }
        }

        return players;
    }

    public VRCPlayerApi[] GetPermittedPlayers()
    {
        VRCPlayerApi[] players = new VRCPlayerApi[0];
        
        foreach(VRCPlayerApi player in VRCPlayerApi.GetPlayers())
        {
            if (player != null && player.IsValid() && Board.IsPermitted(player)) players = Utilities.AddToArray(players, player);
        }

        Debugger.Warn(this, $"Permitted Players count from GetPermittedPlayers(): {players.Length}");
        return players;
    }

    public int GetPlayerCount()
    {
        int index = 0;
        foreach (VRCPlayerApi player in VRCPlayerApi.GetPlayers()) { if (player != null && player.IsValid()) { index++; } }
        return index;
    }

    public void RegisterProp(GameObject prop)
    {
        ObjectPool = AppendToArray(ObjectPool, prop);
    }

    public void ClientTeleport(Vector3 Position, Quaternion Rotation = new Quaternion())
    {
        VRCPlayerApi LocalPlayer = GetLocalPlayer();
        if (LocalPlayer == null || !LocalPlayer.IsValid()) { return; }
        LocalPlayer.TeleportTo(Position, Rotation);
        LocalPlayer.SetVelocity(Vector3.zero);
        Board.HideMenu();
        Debugger.Info(this, $"LocalPlayer was teleported to ({Position.x}, {Position.y}, {Position.z})");
    }

    [NetworkCallable(maxEventsPerSecond: 2)]
    public void _teleportTo(int playerId)
    {
        VRCPlayerApi RemotePlayer = VRCPlayerApi.GetPlayerById(playerId);
        if (RemotePlayer == null || !RemotePlayer.IsValid()) { return; }
        Vector3 Position = RemotePlayer.GetPosition();
        Quaternion Rotation = RemotePlayer.GetRotation();
        ClientTeleport(Position, Rotation);

        VRCPlayerApi client = GetLocalPlayer();
        Debugger.Info(this, $"LocalPlayer was teleported to RemotePlayer '{RemotePlayer.displayName}'");
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _remoteBringPlayer(int targetId)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        if (RemotePlayer == null || !RemotePlayer.IsValid()) { return; }
        if (!Board.IsPermitted(RemotePlayer)) {
            Debugger.Warn(this, $"Bring Event was dropped due to RemotePlayer '{RemotePlayer.displayName}' not permitted to call this NetworkEvent");
            return;
        }
        if (!Settings.clientAllowBringing)
        {
            Debugger.Info(this, $"Bring Event to RemotePlayer '{RemotePlayer.displayName}' was dropped based on MenuBoard Client Settings");
            return;
        }
        
        if (LocalPlayer.playerId != targetId) { return; }
        Vector3 Position = RemotePlayer.GetPosition();
        Quaternion Rotation = RemotePlayer.GetRotation();
        ClientTeleport(Position, Rotation);
        // TeleportTo()
        // LocalPlayer.TeleportTo(Position, Rotation);
        LocalPlayer.SetVelocity(Vector3.zero);
        Debugger.Info(this, $"LocalPlayer was teleported to '{RemotePlayer.displayName}' via Bring Request");
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _setVoiceLevel(int voiceLevel)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        if (RemotePlayer == null || !RemotePlayer.IsValid()) { return; }

        switch (voiceLevel)
        {
            case (int)MB_VoiceLevel.Whisper:
                RemotePlayer.SetVoiceDistanceNear(0);
                RemotePlayer.SetVoiceDistanceFar(Settings.VoiceLevelWhisper);
                Debugger.Info(this, $"RemotePlayer '{RemotePlayer.displayName}' voice level was set to 'Whisper'");
                break;
            case (int)MB_VoiceLevel.Normal:
                RemotePlayer.SetVoiceDistanceNear(0);
                RemotePlayer.SetVoiceDistanceFar(Settings.VoiceLevelNormal);
                Debugger.Info(this, $"RemotePlayer '{RemotePlayer.displayName}' voice level was set to 'Normal'");
                break;
            case (int)MB_VoiceLevel.Shout:
                RemotePlayer.SetVoiceDistanceNear(Settings.VoiceLevelShout/2);
                RemotePlayer.SetVoiceDistanceFar(Settings.VoiceLevelShout);
                Debugger.Info(this, $"RemotePlayer '{RemotePlayer.displayName}' voice level was set to 'Shout'");
                break;
            case (int)MB_VoiceLevel.Global:
                RemotePlayer.SetVoiceDistanceNear(Settings.VoiceLevelGlobal);
                RemotePlayer.SetVoiceDistanceFar(Settings.VoiceLevelGlobal);
                Debugger.Info(this, $"RemotePlayer '{RemotePlayer.displayName}' voice level was set to 'Global'");
                break;
            default:
                RemotePlayer.SetVoiceDistanceNear(0);
                RemotePlayer.SetVoiceDistanceFar(Settings.VoiceLevelNormal);
                break;
        }
    }

    [NetworkCallable(maxEventsPerSecond: 2)]
    public void _updateObjectVisibleState(int propId, bool newState, int remoteId)
    {
        if (remoteId == -1 || remoteId == LocalPlayer.playerId)
        {
            GameObject prop = ObjectPool[propId];
            if (prop)
            {
                Debugger.Info(this, $"Network Event: Updated Object '{prop.name}' active state");
                prop.SetActive(newState);
            }
        }
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _remoteRespawnPlayer(int targetId)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        if (RemotePlayer == null || !RemotePlayer.IsValid()) { return; }

        if (!Board.IsPermitted(NetworkCalling.CallingPlayer)) {
            Debugger.Warn(this, $"Respawn Event was dropped due to RemotePlayer '{RemotePlayer.displayName}' not permitted to call this NetworkEvent");
            return;
        }
        
        if (LocalPlayer.playerId != targetId) { return; }
        ClientTeleport(Settings.Spawnpoint.position, Settings.Spawnpoint.rotation);
        // LocalPlayer.TeleportTo(Settings.Spawnpoint.position, Settings.Spawnpoint.rotation);
        LocalPlayer.SetVelocity(Vector3.zero);
        Debugger.Info(this, $"LocalPlayer was respawned by '{RemotePlayer.displayName}'");
    }

    [NetworkCallable(maxEventsPerSecond: 2)]
    public void _updateObjectAnimation(int objectId, string Track, MB_Playback playback)
    {
        GameObject prop = ObjectPool[objectId];
        if (prop == null) { return; }
        Debugger.Info(this, $"Network Event: Animating Object '{prop.name}' on track '{Track}'. Playback: {playback}");
        foreach (Transform child in ObjectList.transform)
        {
            ObjectAnimationController controller = child.GetComponent<ObjectAnimationController>();
            if (controller && controller.track == Track)
            {
                switch (playback)
                {
                    case MB_Playback.Play:
                        controller.PlayTrack();
                        break;
                    case MB_Playback.Pause:
                        controller.PauseTrack();
                        break;
                    case MB_Playback.Reset:
                        controller.ResetTrack();
                        break;
                    default:
                        return;
                }
            }
        }
        
    }

    private GameObject[] AppendToArray(GameObject[] arr, GameObject obj)
    {
        GameObject[] newArr = new GameObject[arr.Length + 1];
        for (int i = 0; i < arr.Length; i++) { newArr[i] = arr[i]; }
        newArr[arr.Length] = obj;
        return newArr;
    }
    
    public void UpdateObjectAnimation(GameObject Object, string Track, MB_Playback playback)
    {
        int index = 0;
        foreach (GameObject prop in ObjectPool)
        {
            if (prop == Object)
            {
                SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_updateObjectAnimation), index, Track, playback);
                Debugger.Info(this, $"Network Event: Sent RemotePlayers Animation event for Object: '{Object.name}' | Track: {Track} | Playback: {playback}");
                return;
            }
            index++;
        }
    }

    public void UpdateObjectVisibleState(GameObject Object, bool newState, int remoteId = -1)
    {
        int index = 0;
        foreach (GameObject prop in ObjectPool)
        {
            if (prop == Object)
            {
                SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_updateObjectVisibleState), index, newState, remoteId);
                Debugger.Info(this, $"Network Event: Sent RemotePlayers updated active state for Object '{Object.name}'");
                return;
            }
            index++;
        }
    }

    public void SetVoiceLevel(MB_VoiceLevel voiceLevel)
    {
        VRCPlayerApi localPlayer = GetLocalPlayer();
        currentVoiceLevel = voiceLevel;
        SendCustomNetworkEvent(NetworkEventTarget.Others, nameof(_setVoiceLevel), (int)voiceLevel);
        Debugger.Info(this, $"LocalPlayer updated their VoiceLevel to {voiceLevel}");
    }

    public void TeleportTo(int remoteId)
    {
        SendCustomNetworkEvent(NetworkEventTarget.Self, nameof(_teleportTo), remoteId);
        Board.HideMenu();
    }

    public void BringPlayer(int remoteId)
    {
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_remoteBringPlayer), remoteId);
        Debugger.Info(this, $"LocalPlayer sent Bring Request network event to remote playerId '{remoteId}'");
        Board.HideMenu();
    }

    public void RespawnPlayer(int remoteId)
    {
        if (Settings.Spawnpoint == null)
        {
            Debug.LogWarning("[MB_Networker] RespawnPlayer command dropped. Spawnpoint is not defined in the Board Settings.");
        }
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_remoteRespawnPlayer), remoteId);
        Debugger.Info(this, $"LocalPlayer sent Respawn network event to remote playerId '{remoteId}'");
        Board.HideMenu();
    }

    // Late joiner event
    public override void OnPlayerJoined(VRCPlayerApi player)
    {
        // VRCPlayerApi client = GetLocalPlayer();
        if (LocalPlayer.playerId == player.playerId) { return; }
        if (LocalPlayer != null && LocalPlayer.isMaster)
        {
            Debugger.Info(this, $"Late-Joiner connected, attempting to syncronize objects to other players.");
            int index = 0;
            foreach (GameObject Object in ObjectPool)
            {
                SendCustomNetworkEvent(NetworkEventTarget.Others, nameof(_updateObjectVisibleState), index, Object.activeSelf, -1);
                index++;
            }
        }
        SetVoiceLevel(currentVoiceLevel);
    }
}
