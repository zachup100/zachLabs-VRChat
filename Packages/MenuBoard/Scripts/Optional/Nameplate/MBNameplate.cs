using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MBNameplate : UdonSharpBehaviour
{
    public MBNameplateController Controller;
    public GameObject ContentBody;
    public MenuBoard Board;
    public GameObject PermittedIcon;
    public GameObject MasterIcon;
    public TMP_Text CharacterNameLabel;
    public TMP_Text TitleLabel;
    private MenuBoardDebugger Debugger;
    private MenuBoardUtilities Utilities;
    private bool Active = false;
    private VRCPlayerApi TargetPlayer;
    private int RemotePlayerId = -1;
    private string CharacterName = "";
    private string Title = "";
    private bool Revealed = false;
    private bool Permitted = false;
    private bool _Ready = false;
    private GameObject self;

    void Start()
    {
        self = gameObject;
        if (!Board) { Debug.LogError($"<color=#ff5947>[{self.name}] Property 'Board' is not assigned. This may result in future UdonBehavior halting or unintended behavior.</color>"); return; }
        Debugger = Board.GetDebugger();
        Utilities = Board.GetUtilities();
        if (!Utilities) { Debugger.Error(this, "Unable to get 'Utilities' from 'Board'. This may result in future UdonBehavior halting or unintended behavior."); return; }
        _Ready = true;
    }

    public void Assign(VRCPlayerApi RemotePlayer)
    {
        if (TargetPlayer != null) { return; }
        TargetPlayer = RemotePlayer;
        CharacterName = RemotePlayer.displayName;
        Title = "";
        Permitted = Board.IsPermitted(RemotePlayer);
        RemotePlayerId = RemotePlayer.playerId;
        UpdateNameplate();
        Active = true;
    }

    public VRCPlayerApi GetPlayer()
    {
        return TargetPlayer;
    }

    public int GetPlayerId()
    {
        return RemotePlayerId;
    }

    public void SetRevealed(bool state) {
        Revealed = state;
        UpdateNameplate();
    }

    public void SetCharacterName(string text)
    {
        CharacterName = Utilities.Truncate(text, Controller.MaxTextLength);
        UpdateNameplate();
    }

    public string GetCharacterName()
    {
        return CharacterName;
    }

    public void SetTitle(string text)
    {
        Title = Utilities.Truncate(text, Controller.MaxTextLength);
        UpdateNameplate();
    }

    public string GetTitle()
    {
        return Title;
    }

    public void UpdateNameplate()
    {
        if (!_Ready) { return; }
        if (TargetPlayer == null || !IsActive()) { return; }
        PermittedIcon.SetActive(Permitted);
        MasterIcon.SetActive(TargetPlayer.isMaster);

        if (Controller.HideNames)
        {
            CharacterNameLabel.text = Revealed ? CharacterName : Controller.HiddenName;
        }
        else
        {
            CharacterNameLabel.text = CharacterName;
        }

        if (Controller.HideTitles)
        {
            TitleLabel.text = Revealed ? Title : Controller.HiddenTitle;
        }
        else
        {
            TitleLabel.text = Title;
        }
    }

    public bool IsActive() { return Active; }
    public void SetActive(bool state) {
        Active = state;
        if (ContentBody) { ContentBody.SetActive(state); }
    }
}
