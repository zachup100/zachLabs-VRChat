using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;


[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoard : UdonSharpBehaviour
{
    public MenuBoardSettings Settings;
    public MenuBoardNetworker Networker;
    public MenuBoardUtilities Utilities;
    public MenuBoardDebugger Debugger;
    public GameObject CanvasRoot;
    private VRCPlayerApi LocalPlayer;
    private GameObject self;
    private VRCPickup pickup;

    void Start()
    {
        self = gameObject;
        Debugger.Info(this, $"Initializing MenuBoard: '{self.name}'");

        if (!Settings) { Debugger.Error(this, $"'{self.name}' is missing the Board Settings Component! This is required for this MenuBoard to function properly!", true); }
        if (!Networker) { Debugger.Error(this, $"'{self.name}' is missing the Networker GameObject! This is required for this MenuBoard to function properly!", true); }
        if (!Utilities) { Debugger.Error(this, $"'{self.name}' is missing the Menu Board Utilities Component! This is required for this MenuBoard to function properly!", true); }
        if (!CanvasRoot) { Debugger.Error(this, $"'{self.name}' is missing the Canvas GameObject! This is required for this MenuBoard to function properly!", true); }

        if (!Settings || !Networker || !Utilities || !CanvasRoot) {
            Debugger.Error(this, $"Exiting initialize setup for '{self.name}' due to a missing dependency!", true);
            return;
        }

        if (Settings.BoardTitleLabel) { Settings.BoardTitleLabel.text = Settings.MenuBoardName; }

        pickup = GetComponent<VRCPickup>();
        if (pickup) { pickup.pickupable = Settings.clientBoardPickup; }

        Debugger.Info(this, $"Showing '{self.name}' and cycling menus to ensure they're loaded for the first time.");
        ShowMenu(true);
        if (!GetSidebar().activeSelf) { ToggleSidebar(); }
        foreach (Transform child in GetBody().transform) { child.gameObject.SetActive(true); }
        foreach (Transform child in GetBody().transform) { child.gameObject.SetActive(false); }
        SwitchMenu(GetBody().transform.Find("Home").gameObject);
        ToggleSidebar();
        HideMenu();
        SendCustomEventDelayedSeconds("onPlayerCountChanged", 2);
        LocalPlayer = Networker.GetLocalPlayer();
        Debugger.Info(this, $"Successfully initialized '{self.name}'");
    }

    /// <summary>
    /// Show the MenuBoard GameObject. This will enable the MenuBoard GameObject and moves it in front of the Client VRChat Player.
    /// If VRCPlayerApi fails, it will position at Vector3(0, 100, 0).
    /// </summary>
    /// <param name="IsLoading"></param>
    public void ShowMenu(bool IsLoading = false)
    {
        Debugger.Warn(this, "ShowMenu() code was changed here. Ensure this works properly in a live-session!");
        VRCPlayerApi.TrackingData TrackingData = new VRCPlayerApi.TrackingData();
        if (!IsLoading) { TrackingData = LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head); }

        CanvasRoot.SetActive(true);
        Vector3 Position = IsLoading ? new Vector3(0, 100, 0) : (TrackingData.position + TrackingData.rotation * Vector3.forward * 1.25f);
        Quaternion Rotation = IsLoading ? new Quaternion() : Quaternion.LookRotation(Position - TrackingData.position);
        
        // Position = trackingData.position + trackingData.rotation * Vector3.forward * 1.25f;
        // Rotation = Quaternion.LookRotation(Position - trackingData.position);

        self.transform.SetPositionAndRotation(Position, Rotation);
        Debugger.Info(this, "Menu was shown");
    }

    /// <summary>
    /// Hide the MenuBoard GameObject. This will disable the MenuBoard GameObject and moves it up by 500 on the Y axis.
    /// </summary>
    public void HideMenu()
    {
        if (GetSidebar().activeSelf && !Settings.clientKeepSidebar) { ToggleSidebar(); }
        CanvasRoot.SetActive(false);
        Vector3 oldPosition = self.transform.position;
        self.transform.position = oldPosition + new Vector3(0, 500, 0);
        if (!Settings.clientKeepCurrentMenu) { SwitchMenu(Settings.DefaultMenu); }
        Debugger.Info(this, "Menu was hidden");
    }

    /// <summary>
    /// Set the MenuBoard GameObject's Scale
    /// </summary>
    /// <param name="scale"></param>
    public void SetScale(MenuBoardScale scale)
    {
        switch (scale)
        {
            case MenuBoardScale.Small:
                self.transform.localScale = new Vector3(0.75f, 0.75f, 0.02f);
                Debugger.Info(this, "Scale was adjusted to 'Small'");
                break;
            case MenuBoardScale.Normal:
                self.transform.localScale = new Vector3(1f, 1f, 0.02f);
                Debugger.Info(this, "Scale was adjusted to 'Normal'");
                break;
            case MenuBoardScale.Large:
                self.transform.localScale = new Vector3(1.25f, 1.25f, 0.02f);
                Debugger.Info(this, "Scale was adjusted to 'Large'");
                break;
            default:
                self.transform.localScale = new Vector3(1f, 1f, 0.02f);
                Debugger.Info(this, "Scale was adjusted to 'Normal'");
                break;
        }
    }

    /// <summary>
    /// Returns CanvasRoot.activeSelf state. If CanvasRoot is not assigned, this will return false.
    /// </summary>
    /// <returns></returns>
    public bool IsVisible()
    {
        if (CanvasRoot == null) { return false; }
        return CanvasRoot.activeSelf;
    }

    /// <summary>
    /// Cycles through every GameObject inside of GetBody() and sets TargetMenu.SetActive(true), while any other GameObjects are set to false.
    /// </summary>
    /// <param name="TargetMenu"></param>
    public void SwitchMenu(GameObject TargetMenu)
    {
        GameObject _Body = GetBody();
        foreach (Transform _Menu in _Body.transform)
        {
            GameObject Menu = _Menu.gameObject;
            if (Menu == TargetMenu) { Menu.SetActive(true); }
            else { Menu.SetActive(false); }
        }
        Debugger.Info(this, $"Now displaying '{TargetMenu.name}' menu");
    }

    /// <summary>
    /// Toggles the active state of the Sidebar using GameObject.SetActive()
    /// </summary>
    public void ToggleSidebar()
    {
        GameObject Sidebar = GetSidebar();
        Sidebar.SetActive(!Sidebar.activeSelf);
    }

    // to be documented
    private void onPlayerCountChanged()
    {
        if (!Settings) { return; }
        if (Settings.PlayerCountLabel) { Settings.PlayerCountLabel.text = string.Format(Settings.PlayerCountFormat, VRCPlayerApi.GetPlayerCount().ToString()); }
        if (Settings.InstanceMasterLabel) { Settings.InstanceMasterLabel.text = string.Format(Settings.InstanceMasterFormat, Networking.Master.displayName); }
    }

    /// <summary>
    /// Returns true if the VRChat Player's displayName matches one of the DisplayNames inside of MenuBoardSettings.PermittedUsers array.
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public bool IsPermitted(VRCPlayerApi player = null)
    {
        if (player == null) { player = Networker.GetLocalPlayer(); }
        if (!player.IsValid()) { return false; }
        if (!Settings.EnablePermissions) { return true; }
        foreach (string displayName in Settings.PermittedUsers) { if (player.displayName == displayName) return true; }
        return false;
    }

    void FixedUpdate()
    {
        GameObject ScreenOverlay = Settings.ScreenOverlay;
        if (ScreenOverlay)
        {
            ScreenOverlay.SetActive(Settings.clientOverlayEnabled);
            if (ScreenOverlay.activeSelf)
            {
                Transform VoiceLevel = ScreenOverlay.transform.Find("VoiceLevel");
                if (VoiceLevel) { VoiceLevel.gameObject.SetActive(Settings.clientVoiceLevelOverlay); }

                Transform Requests = ScreenOverlay.transform.Find("Requests");
                if (Requests) { Requests.gameObject.SetActive(Settings.clientRequestsOverlay); }

                Transform WhisperLevel = VoiceLevel.Find("Whisper");
                Transform ShoutLevel = VoiceLevel.Find("Shout");
                Transform GlobalLevel = VoiceLevel.Find("Global");
                if (WhisperLevel) { WhisperLevel.gameObject.SetActive(Networker.currentVoiceLevel == MB_VoiceLevel.Whisper); }
                if (ShoutLevel) { ShoutLevel.gameObject.SetActive(Networker.currentVoiceLevel == MB_VoiceLevel.Shout); }
                if (GlobalLevel) { GlobalLevel.gameObject.SetActive(Networker.currentVoiceLevel == MB_VoiceLevel.Global); }
            }

            
        }

        if (pickup) { pickup.pickupable = Settings.clientBoardPickup; }
        if (IsVisible() && Vector3.Distance(LocalPlayer.GetPosition(), self.transform.position) > 6f) { HideMenu(); }
    }

    void Update() // Updates the Screen Overlay if it exists and it's enabled in the worldspace.
    {
        GameObject ScreenOverlay = Settings.ScreenOverlay;
        if (ScreenOverlay || ScreenOverlay.activeSelf)
        {
            Transform canvasTransform = ScreenOverlay.transform;
            VRCPlayerApi.TrackingData head = Networking.LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
            Vector3 targetPos = head.position + head.rotation * new Vector3(0, 0, 0.5f);
            canvasTransform.position = targetPos;
            canvasTransform.rotation = head.rotation;
        }

        Canvas MainCanvas = CanvasRoot.GetComponent<Canvas>();
        Transform Backside = transform.Find("Backside");
        Canvas BacksideCanvas = Backside ? Backside.GetComponent<Canvas>() : null;

        Vector3 toPlayer = LocalPlayer.GetPosition() - transform.position;
        float dot = Vector3.Dot(transform.forward, toPlayer.normalized);
        MainCanvas.enabled = dot < 0f;
        if (BacksideCanvas) { BacksideCanvas.enabled = dot > 0f; }
    }

    public override void OnPlayerJoined(VRCPlayerApi player) { onPlayerCountChanged(); }
    public override void OnPlayerLeft(VRCPlayerApi player) { SendCustomEventDelayedSeconds(nameof(onPlayerCountChanged), 2); }

    public void SetScaleSmall() { SetScale(MenuBoardScale.Small); }
    public void SetScaleNormal() { SetScale(MenuBoardScale.Normal); }
    public void SetScaleLarge() { SetScale(MenuBoardScale.Large); }

    public MenuBoardSettings GetSettings() { return Settings; }
    public MenuBoardNetworker GetNetworker() { return Networker; }
    public MenuBoardUtilities GetUtilities() { return Utilities; }
    public MenuBoardDebugger GetDebugger() { return Debugger; }

    /// <summary>
    /// Returns the Body GameObject if it's a child of the Canvas GameObject
    /// </summary>
    /// <returns></returns>
    private GameObject GetBody() { return CanvasRoot.transform.Find("Body").gameObject; }

    /// <summary>
    /// Returns the Sidebar GameObject if it's a child of the Canvas GameObject
    /// </summary>
    /// <returns></returns>
    private GameObject GetSidebar() { return CanvasRoot.transform.Find("Sidebar").gameObject; }
}