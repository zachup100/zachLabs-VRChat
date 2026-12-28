using TMPro;
using UdonSharp;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class ChatNetworker : UdonSharpBehaviour
{
    public MenuBoard Board;
    public ChatboxController Chatbox;
    public TMP_Text ChannelLabel;
    private MenuBoardNetworker Networker;
    private MenuBoardSettings Settings;
    private MenuBoardDebugger Debugger;
    private MB_ChatChannel ChatChannel = MB_ChatChannel.Global;

    void Start()
    {
        Settings = Board.GetSettings();
        Networker = Board.GetNetworker();
        Debugger = Board.GetDebugger();
    }

    public void SwitchChatChannel()
    {
        switch (ChatChannel)
        {
            case MB_ChatChannel.Global:
                if (Settings.EnableLocalChat)
                {
                    ChatChannel = MB_ChatChannel.Local;
                    if (ChannelLabel) { ChannelLabel.text = "Local"; }
                }
                else if (Settings.EnableStaffChat && Board.IsPermitted()) {
                    ChatChannel = MB_ChatChannel.Staff;
                    if (ChannelLabel) { ChannelLabel.text = "Staff"; }
                }
                else if (Board.IsPermitted()) {
                    ChatChannel = MB_ChatChannel.System;
                    if (ChannelLabel) { ChannelLabel.text = "System"; }
                }
                else
                {
                    ChatChannel = MB_ChatChannel.Global;
                    if (ChannelLabel) { ChannelLabel.text = "Global"; }
                }
                break;
            case MB_ChatChannel.Local:
                if (Settings.EnableStaffChat && Board.IsPermitted()) {
                    ChatChannel = MB_ChatChannel.Staff;
                    if (ChannelLabel) { ChannelLabel.text = "Staff"; }
                }
                else if (Board.IsPermitted()) {
                    ChatChannel = MB_ChatChannel.System;
                    if (ChannelLabel) { ChannelLabel.text = "System"; }
                }
                else
                {
                    ChatChannel = MB_ChatChannel.Global;
                    if (ChannelLabel) { ChannelLabel.text = "Global"; }
                }
                break;
            case MB_ChatChannel.Staff:
                if (Board.IsPermitted()) {
                    ChatChannel = MB_ChatChannel.System;
                    if (ChannelLabel) { ChannelLabel.text = "System"; }
                }
                else
                {
                    ChatChannel = MB_ChatChannel.Global;
                    if (ChannelLabel) { ChannelLabel.text = "Global"; }
                }
                break;
            case MB_ChatChannel.System:
                ChatChannel = MB_ChatChannel.Global;
                if (ChannelLabel) { ChannelLabel.text = "Global"; }
                break;
            default:
                ChatChannel = MB_ChatChannel.Global;
                if (ChannelLabel) { ChannelLabel.text = "Global"; }
                break;
        }
    }

    public void SendChatMessage(string message)
    {
        switch(ChatChannel)
        {
            case MB_ChatChannel.Global:
                SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_global_message_received), message);
                break;
            case MB_ChatChannel.Local:
                if (Settings.EnableLocalChat)
                {
                    SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_local_message_received), message);
                }
                break;
            case MB_ChatChannel.Staff:
                if (Settings.EnableStaffChat)
                { 
                    SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_staff_message_received), message);
                }
                break;
            case MB_ChatChannel.System:
                SendSystemMessage(message);
                break;
        }
    }

    public void SendSystemMessage(string message)
    {
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_on_system_message_received), message);
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_global_message_received(string message)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        Debugger.Info(this, $"Received Global Chat Message from '{RemotePlayer.displayName}'");
        Chatbox.AddPlayerMessage(RemotePlayer, message, Settings.PlayerChatFormat);
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_local_message_received(string message)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        VRCPlayerApi LocalPlayer = Networker.GetLocalPlayer();
        Debugger.Info(this, $"Received Local Chat Message from '{RemotePlayer.displayName}'");
        if ((RemotePlayer.GetPosition() - LocalPlayer.GetPosition()).magnitude <= Settings.LocalChatRange)
        {
            Chatbox.AddPlayerMessage(RemotePlayer, message, Settings.LocalChatFormat);
        }
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_staff_message_received(string message)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        Debugger.Info(this, $"Received Staff Chat Message from '{RemotePlayer.displayName}'");
        if (Board.IsPermitted() && Board.IsPermitted(RemotePlayer))
        {
            Chatbox.AddPlayerMessage(RemotePlayer, message, Settings.StaffChatFormat);
        }
    }

    [NetworkCallable(maxEventsPerSecond: 1)]
    public void _on_system_message_received(string message)
    {
        VRCPlayerApi RemotePlayer = NetworkCalling.CallingPlayer;
        Debugger.Info(this, $"Received System Message from '{RemotePlayer.displayName}'");
        Chatbox.AddSystemMessage(message);
    }
}
