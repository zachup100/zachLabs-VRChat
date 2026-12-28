using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SettingsToggleOption : UdonSharpBehaviour
{
    public MenuBoard Board;
    private MenuBoardSettings Settings;
    public MenuBoardClientSetting TargetSetting;
    public GameObject Checkbox;
    private GameObject self;

    void Start() {
        self = gameObject;

        if (!Board) { Debug.LogError($"[{name}] Board is not assigned for setting '{self.name}'. This setting toggle will likely not work."); return; }

        Settings = Board.GetSettings();
        if (!Settings) { Debug.LogError($"[{name}] Unable to retrieve Settings from Board '{Board.name}'. This setting toggle will likely not work."); return; }

        UpdateCheckbox();
    }

    public void UpdateCheckbox() {
        if (!Checkbox) { return; }
        Checkbox.SetActive(GetSettingValue());
    }

    public void OnClicked()
    {
        bool Current = GetSettingValue();

        switch (TargetSetting)
        {
            case MenuBoardClientSetting.AcceptRequests:       Settings.clientAcceptRequests = !Current;        break;
            case MenuBoardClientSetting.AllowBringing:        Settings.clientAllowBringing = !Current;         break;
            case MenuBoardClientSetting.NotificationSound:    Settings.clientNotificationSound = !Current;     break;
            case MenuBoardClientSetting.OverlayEnabled:       Settings.clientOverlayEnabled = !Current;        break;
            case MenuBoardClientSetting.RequestsOverlay:      Settings.clientRequestsOverlay = !Current;       break;
            case MenuBoardClientSetting.VoiceLevelOverlay:    Settings.clientVoiceLevelOverlay = !Current;     break;
            case MenuBoardClientSetting.BoardPickup:          Settings.clientBoardPickup = !Current;           break;
            case MenuBoardClientSetting.KeepSidebar:          Settings.clientKeepSidebar = !Current;           break;
            case MenuBoardClientSetting.KeepCurrentMenu:      Settings.clientKeepCurrentMenu = !Current;       break;
            case MenuBoardClientSetting.CloseButtonInteract:  Settings.clientCloseButtonInteract = !Current;   break;
            case MenuBoardClientSetting.ShowOtherNameplate:   Settings.clientShowOtherNameplate = !Current;    break;
            case MenuBoardClientSetting.ShowOwnNameplate:     Settings.clientShowOwnNameplate = !Current;      break;
            default: break;
        }

        UpdateCheckbox();
    }

    private bool GetSettingValue()
    {
        switch (TargetSetting)
        {
            case MenuBoardClientSetting.AcceptRequests:       return Settings.clientAcceptRequests;
            case MenuBoardClientSetting.AllowBringing:        return Settings.clientAllowBringing;
            case MenuBoardClientSetting.NotificationSound:    return Settings.clientNotificationSound;
            case MenuBoardClientSetting.OverlayEnabled:       return Settings.clientOverlayEnabled;
            case MenuBoardClientSetting.RequestsOverlay:      return Settings.clientRequestsOverlay;
            case MenuBoardClientSetting.VoiceLevelOverlay:    return Settings.clientVoiceLevelOverlay;
            case MenuBoardClientSetting.BoardPickup:          return Settings.clientBoardPickup;
            case MenuBoardClientSetting.KeepSidebar:          return Settings.clientKeepSidebar;
            case MenuBoardClientSetting.KeepCurrentMenu:      return Settings.clientKeepCurrentMenu;
            case MenuBoardClientSetting.CloseButtonInteract:  return Settings.clientCloseButtonInteract;
            case MenuBoardClientSetting.ShowOtherNameplate:   return Settings.clientShowOtherNameplate;
            case MenuBoardClientSetting.ShowOwnNameplate:     return Settings.clientShowOwnNameplate;
            default: return false;
        }
    }
}

public enum MenuBoardClientSetting
{
    OverlayEnabled,
    AcceptRequests,
    NotificationSound,
    VoiceLevelOverlay,
    RequestsOverlay,
    AllowBringing,
    BoardPickup,
    KeepSidebar,
    KeepCurrentMenu,
    CloseButtonInteract,
    ShowOtherNameplate,
    ShowOwnNameplate
}
