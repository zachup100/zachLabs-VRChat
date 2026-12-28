using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.SDK3.Persistence;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class NotesController : UdonSharpBehaviour
{
    public MenuBoard Board;
    private MenuBoardDebugger Debugger;
    // General
    [Range(8,32)]
    public int MinimumFontSize = 8;
    [Range(16,128)]
    public int MaximumFontSize = 96;
    [Range(1,16)]
    public int FontExtraIncreaseAmount = 5;
    public NotesPageHelper[] NotePages = new NotesPageHelper[0];

    // Persistance
    public bool EnablePersistance = false;
    public string PersistenceId = "MenuBoardNotes";

    // Objects
    public TMP_Text NoteBodyPlaceholder;
    public TMP_Text NoteBodyContent;
    public TMP_InputField NoteInputField;
    public TMP_Text FontSizeLabel;
    public GameObject ClearContentMenu;
    public GameObject SwitchNoteMenu;
    // public Button saveTextButton;
    public TMP_Text CurrentNoteLabel;
    public Button SaveButton;
    public TMP_Text SaveLabel;

    // Private Local Variables
    private VRCPlayerApi LocalPlayer;
    private float CurrentFontSize = 16;
    private float DefaultFontSize = 16;
    private NotesPageHelper CurrentNote;
    private int CurrentNoteId = -1;
    private string SwitchNoteFormat = "You are about to load\n\"Note {0}\"\n\n<b><i><color=#FF0000>You will lose any unsaved changes</color></i></b>.\n\n Continue?";
    private NotesPageHelper TargetNote;
    private int TargetNoteId = -1;
    private string CurrentPersistanceId = "";
    private GameObject self;

    void Start()
    {
        self = gameObject;
        if (!Board) { Debug.LogError($"<color=#ff5947>[{self.name}] Property 'Board' is not assigned. This may result in future UdonBehavior halting or unintended behavior.</color>"); return; }
        Debugger = Board.GetDebugger();

        if (!NoteBodyContent) { Debugger.Error(this, "Property 'NoteBodyContent' is not assigned. This may result in future UdonBehavior halting or unintended behavior."); }
        DefaultFontSize = NoteBodyContent.fontSize;
        CurrentFontSize = DefaultFontSize;
        UpdateFontSizeInfo();
        
        if (SaveButton) { SaveButton.interactable = EnablePersistance; }
        if (ClearContentMenu) { ClearContentMenu.SetActive(false); }
        if (SwitchNoteMenu) { SwitchNoteMenu.SetActive(false); }
        LocalPlayer = Networking.LocalPlayer;

        if (EnablePersistance) { Debugger.Warn(this, "Persistance is enabled. This feature is still experimental and may not properly save notes!"); }
    }

    public void LoadFirstNote()
    {
        if (!NotePages[0]) { Debugger.Error(this, "Failed to execute LoadFirstNote() due to NotePages[0] being null!"); return; }

        TargetNote = NotePages[0];
        TargetNoteId = NotePages[0].pageId;
        CurrentPersistanceId = $"{PersistenceId}_{TargetNoteId}";
        // CurrentPersistanceId = string.Format("{0}_{1}", PersistenceId, TargetNoteId);
        OnSwitchConfirm();
    }

    public void LoadPage(NotesPageHelper helper, int pageId, bool forceLoad = false)
    {
        if (pageId == CurrentNoteId) { return; }
        TargetNote = helper;
        TargetNoteId = pageId;
        if (SwitchNoteMenu && !forceLoad)
        {
            Transform labelObject = SwitchNoteMenu.transform.Find("Label");
            if (labelObject)
            {
                TMP_Text label = labelObject.GetComponent<TMP_Text>();
                if (label) { label.text = string.Format(SwitchNoteFormat, TargetNoteId); }
            }
            SwitchNoteMenu.SetActive(true);
        }
        else
        {
            OnSwitchConfirm();
        }
    }

    public void OnSwitchConfirm()
    {
        CurrentNote = TargetNote;
        CurrentNoteId = TargetNoteId;
        CurrentPersistanceId = $"{PersistenceId}_{TargetNoteId}";
        // CurrentPersistanceId = string.Format("{0}_{1}", PersistenceId, CurrentNoteId);
        if (!TargetNote.storageLoaded) {
            TargetNote.noteStorage = FetchPageContent();
            TargetNote.storageLoaded = true;
        }
        NoteInputField.text = TargetNote.noteStorage;
        if (CurrentNoteLabel) { CurrentNoteLabel.text = string.Format("Note {0}", CurrentNoteId); }
        if (SwitchNoteMenu) { SwitchNoteMenu.SetActive(false); }
    }

    public void OnSwitchCancel()
    {
        SwitchNoteMenu.SetActive(false);
    }

    public string FetchPageContent()
    {
        if (!EnablePersistance) { return ""; }
        string Content = PlayerData.GetString(LocalPlayer, CurrentPersistanceId);
        Debugger.Info(this, $"Loaded NotePage content from PersistenceId '{CurrentPersistanceId}'");
        // Debug.Log(string.Format("[NotesController] Loaded Note Page content from PersistenceId: {0}", CurrentPersistanceId));
        return Content;
    }

    public void SavePageContent()
    {
        CurrentNote.noteStorage = NoteInputField.text;
        if (!EnablePersistance) { return; }
        PlayerData.SetString(CurrentPersistanceId, NoteInputField.text);
        Debugger.Info(this, $"Saved NotePage content to PersistenceId '{CurrentPersistanceId}'");
        // Debug.Log(string.Format("[NotesController] Saved Notes content to PersistenceId: {0}", CurrentPersistanceId));
        if (SaveButton && SaveLabel)
        {
            SaveButton.interactable = false;
            SaveLabel.text = "Saved!";
            SendCustomEventDelayedSeconds("RevertSaveButton", 5);
        }
    }

    public void RevertSaveButton()
    {
        SaveLabel.text = "Save";
        SaveButton.interactable = true;
    }

    public void PromptClearField() { if (ClearContentMenu) { ClearContentMenu.SetActive(true); } else { NoteInputField.text = ""; } }

    public void OnClearConfirm()
    {
        if (ClearContentMenu) { ClearContentMenu.SetActive(false); }
        CurrentNote.noteStorage = "";
        NoteInputField.text = "";
    }

    public void OnClearCancel() { ClearContentMenu.SetActive(false); }

    // Text Management

    private void UpdateFontSizeInfo()
    {
        NoteBodyContent.fontSize = CurrentFontSize;
        NoteBodyPlaceholder.fontSize = CurrentFontSize;
        if (FontSizeLabel) { FontSizeLabel.text = CurrentFontSize.ToString(); }
    }

    public void IncreaseFont() { CurrentFontSize = Mathf.Clamp(CurrentFontSize + 1, MinimumFontSize, MaximumFontSize); UpdateFontSizeInfo(); }
    public void IncreaseFontExtra() { CurrentFontSize = Mathf.Clamp(CurrentFontSize + FontExtraIncreaseAmount, MinimumFontSize, MaximumFontSize); UpdateFontSizeInfo(); }
    public void DecreaseFont() { CurrentFontSize = Mathf.Clamp(CurrentFontSize - 1, MinimumFontSize, MaximumFontSize); UpdateFontSizeInfo(); }
    public void DecreaseFontExtra() { CurrentFontSize = Mathf.Clamp(CurrentFontSize - FontExtraIncreaseAmount, MinimumFontSize, MaximumFontSize); UpdateFontSizeInfo(); }
    public void ResetFontSize() { CurrentFontSize = DefaultFontSize; UpdateFontSizeInfo(); }
    public void AddBold() { NoteInputField.text = string.Format("{0}{1}", NoteInputField.text, "<b>Bold</b>"); }
    public void AddItalic() { NoteInputField.text = string.Format("{0}{1}", NoteInputField.text, "<i>Italic</i>"); }
    public void AddUnderscore() { NoteInputField.text = string.Format("{0}{1}", NoteInputField.text, "<u>Underscore</u>"); }
    public void AddStrikethrough() { NoteInputField.text = string.Format("{0}{1}", NoteInputField.text, "<s>Strikethrough</s>"); }
    public void AddNewLine() { NoteInputField.text = string.Format("{0}{1}", NoteInputField.text, "\nNewline"); }
    public override void OnPlayerRestored(VRCPlayerApi player) { if (!player.isLocal) { return; } LoadFirstNote(); }

}
