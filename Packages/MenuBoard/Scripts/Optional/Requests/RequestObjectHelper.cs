using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class RequestObjectHelper : UdonSharpBehaviour
{
    public MenuBoard board;
    public RequestController controller;
    public TMP_Text requesterLabel;
    public TMP_Text claimedLabel;
    public Button claimButton;
    public string notClaimedFormat = "<i><color=#FFDA21>Not claimed</color></i>";
    public string claimedFormat = "Claimed: <color=#3DFF2D>{0}</color>";
    private MenuBoardNetworker networker;
    private MenuBoardSettings settings;
    private int playerId = -1;
    private int claimerId = -1;

    void Start()
    {
        networker = board.GetNetworker();
        settings = board.GetSettings();
        controller.UpdateIndicator();
    }
    public void OnEnable() { controller.UpdateIndicator(); }

    public void UpdateReport()
    {
        VRCPlayerApi requester = VRCPlayerApi.GetPlayerById(playerId);
        if (requester.IsValid()) { requesterLabel.text = requester.displayName; }

        if (claimerId > 0)
        {
            VRCPlayerApi player = VRCPlayerApi.GetPlayerById(claimerId);
            if (player.IsValid()) { claimedLabel.text = string.Format(claimedFormat, player.displayName); }
            claimButton.interactable = false;
        }
        else { claimedLabel.text = notClaimedFormat; }
        Debug.Log(string.Format("[RequestObjectHelper] Report for PlayerId '{0}' was updated.", playerId));
    }

    public void ClaimRequest()
    {
        SetClaimerId(networker.GetLocalPlayer().playerId);
        controller.ClaimRequest(claimerId, playerId);
    }

    public void SetClaimerId(int playerId)
    {
        if (claimerId > 0) { return; }
        claimerId = playerId;
        UpdateReport();
    }

    public void SetRemoteId(int _playerId)
    {
        if (playerId >= 0) { return; }
        playerId = _playerId;
    }


    public void TeleportRequest()
    {
        if (networker == null || playerId <= 0) { return; }
        controller.Teleport(playerId);
    }

    public void RemoveRequest(bool closeBoard)
    {
        if (closeBoard && settings && settings.clientCloseButtonInteract) { board.HideMenu(); }
        Destroy(gameObject);
    }

    public void timeoutDestroy()
    {
        Debug.Log(string.Format("[RequestObjectController] Request timed out for '{0}'", playerId));
        RemoveRequest(false);
    }

    public void RemoveRequestProxy() { RemoveRequest(true); }
    public int GetClaimerId() { return claimerId; }
    public int GetRemoteId() { return playerId; }
}
