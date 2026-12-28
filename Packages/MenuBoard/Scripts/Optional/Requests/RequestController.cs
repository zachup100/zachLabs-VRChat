using VRC.SDK3.UdonNetworkCalling;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;
using TMPro;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class RequestController : UdonSharpBehaviour
{
    public MenuBoard board;
    public GameObject template;
    public GameObject content;
    public GameObject indicator;
    public AudioSource notificationSound;
    [Range(5, 600)]
    [Tooltip("How long, in seconds, until the request is automatically removed.")]
    public int timeoutDelay = 120;
    private MenuBoardSettings settings;
    private MenuBoardNetworker networker;
    private TMP_Text indicatorLabel;
    private CanvasGroup requestOverlay;
    private int lastRequestCount = -1;
    private Vector3 lastPosition = Vector3.zero;

    void Start() {
        if (template) { template.SetActive(false); }
        if (board == null)
        {
            Debug.LogWarning("[RequestController] Unable to initialize: Missing MenuBoard component");
            return;
        }
        settings = board.GetSettings();
        networker = board.GetNetworker();
        if (settings == null)
        {
            Debug.LogWarning("[RequestController] Unable to initialize: Missing MenuBoard component");
            return;
        }

        Transform numberObject = indicator.transform.Find("Label");
        if (numberObject) { indicatorLabel = numberObject.GetComponent<TMP_Text>(); }

        if (settings)
        {
            GameObject overlay = settings.ScreenOverlay;
            if (overlay == null) { return; }
            Transform requestOverlayTransform = overlay.transform.Find("Requests");
            if (requestOverlayTransform == null) { return; }
            requestOverlay = requestOverlayTransform.GetComponent<CanvasGroup>();
        }
    }

    // Sends a request to all connect clients, to be seen by them
    public void MakePlayerRequest()
    {
        VRCPlayerApi localPlayer = networker.GetLocalPlayer();
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_onPlayerRequestMade), localPlayer.playerId);
        Debug.Log("[RequestController] Sent request over network to All players");
    }

    // When a request has been made, this will create and render it in the menu
    [NetworkCallable(maxEventsPerSecond: 2)]
    public void _onPlayerRequestMade(int remoteId)
    {
        if (!board.IsPermitted()) { return; }
        if (!settings.clientAcceptRequests) { return; }
        VRCPlayerApi remotePlayer = VRCPlayerApi.GetPlayerById(remoteId);
        if (remotePlayer == null || !remotePlayer.IsValid()) { return; }
        if (doesRequestExist(remoteId)) { return; }
        Debug.Log(string.Format("[RequestController] (Received) Request from remotePlayer '{0}'", remotePlayer.displayName));
        GameObject playerCard = Instantiate(template, content.transform);
        RequestObjectHelper playerInfo = playerCard.GetComponent<RequestObjectHelper>();
        if (playerInfo == null) { Destroy(playerCard); return; }
        Transform labelObject = playerCard.transform.Find("Label");
        if (labelObject)
        {
            TMP_Text label = labelObject.GetComponent<TMP_Text>();
            if (label) { label.text = remotePlayer.displayName; }
        }
        playerCard.name = remotePlayer.playerId.ToString();
        playerInfo.SetRemoteId(remoteId);
        playerInfo.UpdateReport();
        playerCard.SetActive(true);
        playerCard.transform.localScale = new Vector3(1,1,1);
        if (settings.clientNotificationSound)
        {
            notificationSound.time = 0;
            notificationSound.Play();
        }
        playerInfo.SendCustomEventDelayedSeconds("timeoutDestroy", timeoutDelay);
    }

    // Updates the Sidebar indiciator
    public void UpdateIndicator()
    {
        if (indicator == null) { return; }
        int count = GetRequestCount();
        if (count == lastRequestCount) { return; }
        lastRequestCount = count;
        bool isActive = count > 0;
        indicator.SetActive(isActive);
        if (requestOverlay) { requestOverlay.alpha = isActive ? 1: 0; }

        if (indicatorLabel == null) { indicator.SetActive(false); return; }        
        if (count > 9) { indicatorLabel.text = "9+"; } else { indicatorLabel.text = count.ToString(); }
    }

    // Get Report GameObject inside of the Content GameObject
    public GameObject GetReport(int remoteId)
    {
        foreach (Transform child in content.transform)
        {
            if (child.name == remoteId.ToString())
            {
                return child.gameObject;
            }
        }
        return null;
    }

    // Send network call to claim a specific request
    public void ClaimRequest(int claimId, int playerId)
    {
        Debug.LogWarning("[RequestController] Sending claim request to other players");
        SendCustomNetworkEvent(NetworkEventTarget.All, nameof(_onRequestClaimed), claimId, playerId);
    }

    // Proxy function to track last position before teleporting
    public void Teleport(int remoteId)
    {
        VRCPlayerApi LocalPlayer = networker.GetLocalPlayer();
        lastPosition = LocalPlayer.GetPosition();
        networker.TeleportTo(remoteId);
    }

    // Check to see if a Request already exists
    private bool doesRequestExist(int remoteId)
    {
        Transform playerCard = content.transform.Find(remoteId.ToString());
        return playerCard != null;
    }

    // Receives a Claim Request, and updates that claim accordingly
    [NetworkCallable(maxEventsPerSecond: 2)]
    public void _onRequestClaimed(int claimerId, int playerId)
    {
        VRCPlayerApi claimer = VRCPlayerApi.GetPlayerById(claimerId);
        VRCPlayerApi reporter = VRCPlayerApi.GetPlayerById(playerId);
        Debug.LogWarning(string.Format("[RequestController] (Recieved) Report for '{0}' is being claimed by '{1}'", reporter.displayName, claimer.displayName));
        GameObject playerCard = GetReport(playerId);
        RequestObjectHelper helper = playerCard.GetComponent<RequestObjectHelper>();
        helper.SetClaimerId(claimerId);
        Debug.LogWarning(string.Format("[RequestController] (Recieved) Report for '{0}' is was claimed by '{1}'", reporter.displayName, claimer.displayName));

    }

    public void FixedUpdate() { UpdateIndicator(); }
    public void ReturnTeleport() { if (lastPosition != null) { networker.ClientTeleport(lastPosition); } }
    public int GetRequestCount() { return content ? content.transform.childCount : 0; }
}
