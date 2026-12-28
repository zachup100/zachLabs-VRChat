using System;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class PlayerListController : UdonSharpBehaviour
{
    public MenuBoard Board;
    public GameObject ListContent;
    public GameObject PlayerListItem;
    public MenuBoardScrollView scrollView;
    public Camera ThumbnailCamera;
    [Range(30, 1800)]
    public int ThumbnailRenderDelay = 120;
    public RenderTexture[] RenderTextures;
    private MenuBoardNetworker Networker;
    private MenuBoardDebugger Debugger;
    private bool Rendering = false;

    void Start()
    {
        if (!Board) { Debug.LogError("[PlayerListController] Property 'Board' was not assigned. PlayerList will not work as intended."); return; }
        Debugger = Board.GetDebugger();
        Networker = Board.GetNetworker();
        if (!Networker) { Debugger.Error(this, "Property 'Networker' was not assigned. PlayerList will not work as intended."); }
        if (!ListContent) { Debugger.Error(this, "Property 'ListContent' was not assigned. PlayerList will not work as intended."); }
        if (!PlayerListItem) { Debugger.Error(this, "Property 'PlayerListItem' was not assigned. PlayerList will not work as intended."); return; }
        PlayerListItem.SetActive(false);
        SendCustomEventDelayedSeconds(nameof(RenderCycle), 5);
    }

    public void RenderCycle()
    {
        RenderPlayerCardPreviews();
        SendCustomEventDelayedSeconds(nameof(RenderCycle), ThumbnailRenderDelay);
    }

    public void CreatePlayerCard(VRCPlayerApi RemotePlayer)
    {
        if (GetPlayerCard(RemotePlayer.playerId)) { return; }
        GameObject PlayerCard = Instantiate(PlayerListItem, ListContent.transform);
        PlayerListHelper CardHelper = PlayerCard.GetComponent<PlayerListHelper>();
        CardHelper.SetPlayerId(RemotePlayer.playerId);
        CardHelper.displayNameLabel.text = $"[{RemotePlayer.playerId}] {RemotePlayer.displayName}";
        CardHelper.SetMaster(RemotePlayer.isMaster);
        CardHelper.SetPermitted(Board.IsPermitted(RemotePlayer));
        PlayerCard.transform.localScale = new Vector3(1,1,1);
        PlayerCard.name = RemotePlayer.playerId.ToString();
        PlayerCard.SetActive(true);
        if (scrollView) { scrollView.updateContentSize(); }
        Debugger.Info(this, $"Created PlayerCard for playerId: {RemotePlayer.playerId}");
    }

    public void RemovePlayerCard(int remoteId)
    {
        Transform PlayerCard = ListContent.transform.Find(remoteId.ToString());
        if (PlayerCard == null) { return; }
        Destroy(PlayerCard.gameObject);
        if (scrollView) { scrollView.updateContentSize(); }
        Debugger.Info(this, $"Removed PlayerCard for playerId: {remoteId}");
    }

    public void RenderPlayerCardPreviews()
    {
        Debugger.Warn(this, "RenderPlayerCardPreviews() is currently experimental, and may prone to UdonBehavior halting. Please report any errors to '·zach·'.");
        if (Rendering) { return; }
        Rendering = true;
        VRCPlayerApi[] players = Networker.GetPlayers();
        GameObject root = ThumbnailCamera.gameObject;
        int index = 0;
        foreach (VRCPlayerApi player in players)
        {
            if (index > RenderTextures.Length-1)
            {
                Debugger.Error(this, $"There was not enough Render Textures for the current player count! RenderTextures: {RenderTextures.Length} | Player Count: {VRCPlayerApi.GetPlayerCount()}");
                break;
            }


            GameObject PlayerCard = GetPlayerCard(player.playerId);
            if (PlayerCard == null) { continue; }
            Transform previewObject = PlayerCard.transform.Find("Thumbnail");
            if (previewObject == null) { continue; }
            RawImage preview = previewObject.GetComponent<RawImage>();
            if (preview == null) { continue; }

            VRCPlayerApi.TrackingData trackingData = player.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
            Vector3 Position = trackingData.position + trackingData.rotation * Vector3.forward * 0.75f;
            Quaternion Rotation = Quaternion.LookRotation(trackingData.position - Position);
            root.transform.SetPositionAndRotation(Position, Rotation);
            ThumbnailCamera.targetTexture = RenderTextures[index];
            ThumbnailCamera.enabled = true;
            ThumbnailCamera.Render();
            ThumbnailCamera.enabled = false;
            preview.texture = RenderTextures[index];
            index++;
        }

        Rendering = false;
        Debugger.Info(this, "RenderPlayerCardPreviews(): Cycled through all the players.");
    }

    public GameObject GetPlayerCard(int remoteId)
    {
        Transform PlayerCardTransform = ListContent.transform.Find(remoteId.ToString());
        if (PlayerCardTransform && PlayerCardTransform.gameObject) { return PlayerCardTransform.gameObject; }
        return null;
    }

    public void ResetPlayerList()
    {
        foreach (Transform child in ListContent.transform) { Destroy(child.gameObject); }
        Debugger.Info(this, "PlayerList was cleared from ResetPlayerList()");
        SendCustomEventDelayedFrames(nameof(BuildPlayerList), 15);
    }

    public void BuildPlayerList()
    {
        int playerCount = VRCPlayerApi.GetPlayerCount();
        foreach (VRCPlayerApi player in VRCPlayerApi.GetPlayers()) { CreatePlayerCard(player); }
        if (scrollView) { scrollView.FocusTop(); }
        Debugger.Info(this, "PlayerList was rebuilt from ResetPlayerList()");
        RenderPlayerCardPreviews();
    }
    public override void OnPlayerJoined(VRCPlayerApi player) { CreatePlayerCard(player); }
    public override void OnPlayerLeft(VRCPlayerApi player) { RemovePlayerCard(player.playerId); }
}
