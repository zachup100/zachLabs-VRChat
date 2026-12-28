using System;
using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Persistence;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardSettings : UdonSharpBehaviour
{
    // General
    public string MenuBoardName = "Menu Board";
    public string PlayerCountFormat = "{0} players";
    public string InstanceMasterFormat = "Instance Master: {0}";
    public GameObject DefaultMenu;
    public GameObject ScreenOverlay;
    public Transform Spawnpoint;


    // Controls
        // PC KEY CODES
    public MB_PCKeyCode PCKeyCode = MB_PCKeyCode.F;
    public MB_PCKeyCode PCKeyCode2 = MB_PCKeyCode.None;

        // VR KEY CODES
    // public MB_VRCheckType VRCheckType = MB_VRCheckType.ButtonPress;

        // FIRST KEY
    public MB_VRKeyCode VRKeyCode = MB_VRKeyCode.Oculus_CrossPlatform_PrimaryHandTrigger;
    [Range(0.15f, 0.85f)]
    public float VRControlWeight = 0.85f;
    public MB_Horizontal VRDirectionH = MB_Horizontal.Left;
    public MB_Vertical VRDirectionV = MB_Vertical.Up;
    
        // SECOND KEY
    public MB_VRKeyCode VRKeyCode2 = MB_VRKeyCode.None;
    [Range(0.15f, 0.85f)]
    public float VRControlWeight2 = 0.85f;
    public MB_Horizontal VRDirectionH2 = MB_Horizontal.Left;
    public MB_Vertical VRDirectionV2 = MB_Vertical.Up;


    // Voice Control
    [Range(1, 50)]
    public int VoiceLevelWhisper = 4;
    [Tooltip("VRChat's Normal voice range is 25.")]
    [Range(1, 50)]
    public int VoiceLevelNormal = 25;
    [Range(1, 100)]
    public int VoiceLevelShout = 40;
    [Range(1, 1000000)]
    public int VoiceLevelGlobal = 1000000;

    /// <summary>
    /// Max amount of chat messages that can be displayed on the Menu Board Chat board.
    /// </summary>
    public bool EnableLocalChat = true;
    public bool EnableStaffChat = true;
    [Range(1, 1000)]
    public int MaxChatMessages = 120;
    /// <summary>
    /// The max length of a chat message. If it's too long, it will be cut off.
    /// </summary>
    [Range(32, 488)]
    public int MaxChatLength = 256;
    [Range(4, 64)]
    public int LocalChatRange = 28;
    [TextArea]
    public string PlayerChatFormat = "{DisplayName} <b><color=#3d3d3d>»</color></b> {Message}";
    [TextArea]
    public string LocalChatFormat = "[Local] {DisplayName} <b><color=#3d3d3d>»</color></b> {Message}";
    [TextArea]
    public string StaffChatFormat = "<b><color=#ff2b14>[Staff]</color> {DisplayName} <color=#3d3d3d>»</color></b> {Message}";
    [TextArea]
    public string SystemChatFormat = "<b><color=#ffae2d>System</color> <color=#3d3d3d>»</color></b> {Message}";


    // Permissions
    [Tooltip("If enabled, this will lock down some of the functions of the board to people in the PermittedUsers array.")]
    public bool EnablePermissions = false;
    [Tooltip("If enabled, toggling the board will require the Local Player to be in the PermittedUsers array.")]
    public bool TogglePermission = false;
    public string[] PermittedUsers = new string[] {};


    // Optional Settings
    public TMP_Text BoardTitleLabel;
    public TMP_Text PlayerCountLabel;
    public TMP_Text InstanceMasterLabel;


    // Client based settings, meant for players at runtime.
    public bool ClientSettingsPersist = true;
    public bool clientOverlayEnabled = true;
    public bool clientAcceptRequests = true;
    public bool clientNotificationSound = true;
    public bool clientVoiceLevelOverlay = true;
    public bool clientRequestsOverlay = true;
    public bool clientAllowBringing = true;
    public bool clientBoardPickup = true;
    public bool clientKeepSidebar = true;
    public bool clientKeepCurrentMenu = true;
    public bool clientCloseButtonInteract = false;
    public bool clientShowOtherNameplate = false;
    public bool clientShowOwnNameplate = false;

    public MenuBoard Board;
    public GameObject SettingsListContent;
    private MenuBoardDebugger Debugger;

    public override void OnPlayerRestored(VRCPlayerApi player) {
        if (!ClientSettingsPersist) { return; }
        if (!player.isLocal) { return; }

        bool overlayEnabled = PlayerData.TryGetBool(player, nameof(clientOverlayEnabled), out bool persistOverlayEnabled);
        clientOverlayEnabled = overlayEnabled ? persistOverlayEnabled : clientOverlayEnabled;
        
        bool acceptRequests = PlayerData.TryGetBool(player, nameof(clientAcceptRequests), out bool persistAcceptRequests);
        clientAcceptRequests = acceptRequests ? persistAcceptRequests : clientAcceptRequests;
        
        bool notifcationSound = PlayerData.TryGetBool(player, nameof(clientNotificationSound), out bool persistNotifcationSound);
        clientNotificationSound = notifcationSound ? persistNotifcationSound : clientNotificationSound;
        
        bool voiceLevelOverlay = PlayerData.TryGetBool(player, nameof(clientVoiceLevelOverlay), out bool persistVoiceLevelOverlay);
        clientVoiceLevelOverlay = voiceLevelOverlay ? persistVoiceLevelOverlay : clientVoiceLevelOverlay;
        
        bool requestsOverlay = PlayerData.TryGetBool(player, nameof(clientRequestsOverlay), out bool persistRequestsOverlay);
        clientRequestsOverlay = requestsOverlay ? persistRequestsOverlay : clientRequestsOverlay;
        
        bool allowBringing = PlayerData.TryGetBool(player, nameof(clientAllowBringing), out bool persistAllowBringing);
        clientAllowBringing = allowBringing ? persistAllowBringing : clientAllowBringing;
        
        bool boardPickup = PlayerData.TryGetBool(player, nameof(clientBoardPickup), out bool persistBoardPickup);
        clientBoardPickup = boardPickup ? persistBoardPickup : clientBoardPickup;
        
        bool keepSidebar = PlayerData.TryGetBool(player, nameof(clientKeepSidebar), out bool persistKeepSidebar);
        clientKeepSidebar = keepSidebar ? persistKeepSidebar : clientKeepSidebar;
        
        bool keepCurrentMenu = PlayerData.TryGetBool(player, nameof(clientKeepCurrentMenu), out bool persistKeepCurrentMenu);
        clientKeepCurrentMenu = keepCurrentMenu ? persistKeepCurrentMenu : clientKeepCurrentMenu;
        
        bool closeButtonInteract = PlayerData.TryGetBool(player, nameof(clientCloseButtonInteract), out bool persistCloseButtonInteract);
        clientCloseButtonInteract = closeButtonInteract ? persistCloseButtonInteract : clientCloseButtonInteract;
        
        bool closeShowOtherNameplate = PlayerData.TryGetBool(player, nameof(clientShowOtherNameplate), out bool persistShowOtherNameplate);
        clientShowOtherNameplate = closeShowOtherNameplate ? persistShowOtherNameplate : clientShowOtherNameplate;
        
        bool closeShowOwnNameplate = PlayerData.TryGetBool(player, nameof(clientShowOwnNameplate), out bool persistShowOwnNameplate);
        clientShowOwnNameplate = closeShowOwnNameplate ? persistShowOwnNameplate : clientShowOwnNameplate;

        Debugger.Info(this, "Loaded Client Settings Persistance");

        if (SettingsListContent)
        {
            foreach (Transform setting in SettingsListContent.transform)
            {
                SettingsToggleOption option = setting.GetComponent<SettingsToggleOption>();
                if (option == null) { continue; }
                option.UpdateCheckbox();
            }
        }
    }

    void Start()
    {
        if (!Board) { Debug.LogError("[MenuboardSettings] Property 'Board' is not assigned. Auto-saving settings will be disabled."); return; }
        Debugger = Board.GetDebugger(); 
        Debugger.Warn(this, "[Experimental] Starting auto-save of client settings persistance");
        SendCustomEventDelayedSeconds(nameof(AutoSave), 30);
    }

    public void AutoSave()
    {
        if (!ClientSettingsPersist) { return; }
        PlayerData.SetBool(nameof(clientOverlayEnabled), clientOverlayEnabled);
        PlayerData.SetBool(nameof(clientAcceptRequests), clientAcceptRequests);
        PlayerData.SetBool(nameof(clientNotificationSound), clientNotificationSound);
        PlayerData.SetBool(nameof(clientVoiceLevelOverlay), clientVoiceLevelOverlay);
        PlayerData.SetBool(nameof(clientRequestsOverlay), clientRequestsOverlay);
        PlayerData.SetBool(nameof(clientAllowBringing), clientAllowBringing);
        PlayerData.SetBool(nameof(clientBoardPickup), clientBoardPickup);
        PlayerData.SetBool(nameof(clientKeepSidebar), clientKeepSidebar);
        PlayerData.SetBool(nameof(clientKeepCurrentMenu), clientKeepCurrentMenu);
        PlayerData.SetBool(nameof(clientCloseButtonInteract), clientCloseButtonInteract);
        PlayerData.SetBool(nameof(clientShowOtherNameplate), clientShowOtherNameplate);
        PlayerData.SetBool(nameof(clientShowOwnNameplate), clientShowOwnNameplate);
        Debugger.Warn(this, "[Experimental] Auto-saved settings.");
        SendCustomEventDelayedSeconds(nameof(AutoSave), 30);
    }
}
