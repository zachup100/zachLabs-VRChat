using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ChatboxController : UdonSharpBehaviour
{
    public MenuBoard Board;
    public GameObject Messages;
    public Scrollbar VerticalScrollBar;
    public GameObject MessageTemplate;
    public GameObject SystemMessageTemplate;
    private MenuBoardSettings Settings;
    private MenuBoardDebugger Debugger;
    private MenuBoardUtilities Utilities;
    private float ScrollValue = 0.0f;
    private bool _Ready = false;

    void Start()
    {
        if (!Board) { Debug.LogError("[ChatboxController] Property 'Board' was not assigned, which will result into issues or errors!"); }
        Debugger = Board.GetDebugger();
        Settings = Board.GetSettings();
        if (!Settings) { Debugger.Error(this, "Failed to obtain Settings from MenuBoard, which will result into issues or errors!"); }
        Utilities = Board.GetUtilities();
        if (!Utilities) { Debugger.Error(this, "Failed to obtain Utilities from MenuBoard, which will result into issues or errors!"); }
        _Ready = true;
        UpdateMessages();
    }

    /// <summary>
    /// Handles creating a Player Message object. Afterwards, calls UpdateMessages();
    /// </summary>
    /// <param name="RemotePlayer"></param>
    /// <param name="Message"></param>
    public void AddPlayerMessage(VRCPlayerApi RemotePlayer, string Message, string Format)
    {
        GameObject newMessage = Instantiate(MessageTemplate, Messages.transform);
        
        TMP_Text label = newMessage.GetComponent<TMP_Text>();
        if (label == null) { return; }
        string DisplayName = "<i>Left Player</i>";
        if (RemotePlayer != null) { DisplayName = RemotePlayer.displayName; }
        label.text = Format
            .Replace("{DisplayName}", DisplayName)
            .Replace("{Message}", Utilities.Truncate(Message, Settings.MaxChatLength));
        
        newMessage.SetActive(true);
        UpdateMessages();
    }

    // Handles creating a System Message object. Afterwards, calls UpdateMessages();
    public void AddSystemMessage(string Message)
    {
        GameObject newMessage = Instantiate(SystemMessageTemplate, Messages.transform);
        
        TMP_Text label = newMessage.GetComponent<TMP_Text>();
        if (label == null) { return; }
        label.text = Settings.SystemChatFormat
            .Replace("{Message}", Utilities.Truncate(Message, Settings.MaxChatLength));
        
        newMessage.SetActive(true);
        UpdateMessages();
    }

    /// <summary>
    /// Cycles through all the messages, removing messages if there is more than BoardSettings.MaxChatMessages.
    /// Afterwards, adjusts the Content size of the messages to fit correctly
    /// </summary>
    public void UpdateMessages()
    {
        float LastScrollValue = ScrollValue;
        int childCount = Messages.transform.childCount;

        if (childCount > Settings.MaxChatMessages)
        {
            while (childCount > Settings.MaxChatMessages)
            {
                Transform child = Messages.transform.GetChild(0);
                if (!child) { continue; }
                GameObject childObject = child.gameObject;
                childObject.SetActive(false);
                childObject.transform.SetParent(transform, false);
                Destroy(childObject);
            }
        }

        float newHeight = 0.0f;
        foreach (Transform child in Messages.transform)
        {
            RectTransform rect = child.GetComponent<RectTransform>();
            if (rect == null) { continue; }
            newHeight += rect.sizeDelta.y;
        }
        
        RectTransform messages = Messages.GetComponent<RectTransform>();
        messages.sizeDelta = new Vector2(0, Mathf.Clamp(newHeight, 1112, 100000000));
        if (LastScrollValue <= 0.1 || LastScrollValue > 1) { VerticalScrollBar.value = 0; }
    }

    void OnEnable() { if (!_Ready) { return; } UpdateMessages(); }
    public void on_scroll_changed() { ScrollValue = Mathf.Clamp(VerticalScrollBar.value, 0.0f, 1.0f); }
}
