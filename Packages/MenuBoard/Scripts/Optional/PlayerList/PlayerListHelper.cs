using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class PlayerListHelper : UdonSharpBehaviour
{
    public MenuBoard board;
    public GameObject permittedIcon;
    public GameObject masterIcon;
    public TMP_Text displayNameLabel;
    public Button bringButton;
    public Button respawnButton;
    private MenuBoardNetworker networker;
    private int remoteId = -1;

    public void SetPlayerId(int targetId)
    {
        if (remoteId > 0) { return; }
        remoteId = targetId;
    }

    public void RequestBring()
    {
        networker.BringPlayer(remoteId);
    }

    public void RequestRespawn()
    {
        networker.RespawnPlayer(remoteId);
    }

    void Start()
    {
        networker = board.GetNetworker();
        if (remoteId <= 0) { gameObject.SetActive(false); }
    }

    public void RequestTeleport() { networker.TeleportTo(remoteId); }
    public int GetPlayerId() { return remoteId; }
    public void SetMaster(bool state) { if (masterIcon) { masterIcon.SetActive(state); } }
    public void SetPermitted(bool state) { if (permittedIcon) { permittedIcon.SetActive(state); } }
}
