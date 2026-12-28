using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.Udon.Common;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardNoclip : UdonSharpBehaviour
{
    public MenuBoard Board;
    public bool RequirePermissions = false;
    public float NoclipSpeed = 1.0f;
    public bool UseHeadRotation = true;
    public bool UseThumbstick = false;
    public Slider NoclipSlider;
    public GameObject NoclipCheckbox;
    public GameObject HeadRotationCheckbox;
    public GameObject ThumbstickCheckbox;
    private MenuBoardNetworker Networker;
    private VRCPlayerApi LocalPlayer;
    private bool RecentlyJumped = false;
    private bool Enabled = false;
    private bool Active = false;
    private bool _Ready = false;

    private Vector3 _position;
    private float speedLongitudinal = 0.0f;
    private float speedHorizontal = 0.0f;
    private float speedVertical = 0.0f;

    void Start()
    {
        Networker = Board.GetNetworker();
        LocalPlayer = Networker.GetLocalPlayer();
        if (NoclipCheckbox) { NoclipCheckbox.SetActive(Enabled); }
        if (HeadRotationCheckbox) { HeadRotationCheckbox.SetActive(UseHeadRotation); }
        if (ThumbstickCheckbox) { ThumbstickCheckbox.SetActive(UseThumbstick); }
        _Ready = true;
    }

    public void ToggleNoclip()
    {
        Enabled = !Enabled;
        RecentlyJumped = Enabled ? RecentlyJumped : false;
        Active = Enabled ? Active : false;
        if (NoclipCheckbox) { NoclipCheckbox.SetActive(Enabled); }
    }

    public void ToggleHeadRotation()
    {
        UseHeadRotation = !UseHeadRotation;
        if (HeadRotationCheckbox) { HeadRotationCheckbox.SetActive(UseHeadRotation); }
    }

    public void ToggleThumbstickControl()
    {
        UseThumbstick = !UseThumbstick;
        if (ThumbstickCheckbox) { ThumbstickCheckbox.SetActive(UseThumbstick); }
    }

    void Update()
    {
        if (!_Ready || !Enabled || !Active) { return; }
        speedVertical = GetVertical();
        
        Quaternion HeadRotation = LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).rotation;
        Quaternion direction = UseHeadRotation ? HeadRotation : Quaternion.Euler(0, HeadRotation.eulerAngles.y, 0);

        Vector3 Offset = speedLongitudinal * (direction * Vector3.forward);
        Offset += speedHorizontal * (direction * Vector3.right);
        Offset += speedVertical * (Quaternion.identity * Vector3.up);
        Offset *= NoclipSpeed * (Time.deltaTime * 2);
        _position = _position + Offset;
        TeleportAndRetainHeadRotation(LocalPlayer, _position, true);

        LocalPlayer.SetVelocity(Vector3.zero);
    }

    private float GetVertical()
    {
        if (!LocalPlayer.IsUserInVR()) { return Input.GetKey(KeyCode.Q) ? -1.0f : Input.GetKey(KeyCode.E) ? 1.0f : 0.0f; }
        float Thumbstick = Input.GetAxisRaw("Oculus_CrossPlatform_SecondaryThumbstickVertical");
        return UseThumbstick ? Thumbstick >= 0.3 || Thumbstick <= -0.3 ? Thumbstick : 0.0f :
                               Input.GetButton("Oculus_CrossPlatform_Button2") ? -1.0f : Input.GetButton("Oculus_CrossPlatform_Button1") ? 1.0f : 0.0f;
    }

    public override void InputJump(bool Pressed, UdonInputEventArgs _args)
    {
        if (!Pressed) { return; }
        if (!_Ready || !Enabled) { return; }
        if (LocalPlayer == null || !LocalPlayer.IsValid()) { return; }
        if (RecentlyJumped)
        {
            RecentlyJumped = false;
            Active = !Active;
            _position = LocalPlayer.GetPosition();
            return;
        }
        RecentlyJumped = true;
        SendCustomEventDelayedSeconds(nameof(ResetJumped), 0.5f);
    }

    public void ResetJumped() { RecentlyJumped = false; }
    public void _on_value_changed() { NoclipSpeed = NoclipSlider.value; }

    // CURRENTLY BORROWED FROM GMMENU: https://github.com/SylanTroh/GMMenu
    public override void InputMoveVertical(float value, UdonInputEventArgs args) { speedLongitudinal = value; }
    public override void InputMoveHorizontal(float value, UdonInputEventArgs args) { speedHorizontal = value; }

    public static Quaternion ProjectOntoYPlane(Quaternion rotation)
    {
        Vector3 projectedForward = Vector3.ProjectOnPlane(rotation * Vector3.forward, Vector3.up);
        return projectedForward == Vector3.zero // Facing straight up or down?
            ? Quaternion.LookRotation(rotation * Vector3.down) // Imagine a head facing staring up. The chin is down.
            : Quaternion.LookRotation(projectedForward.normalized);
    }

    public static void TeleportAndRetainHeadRotation(VRCPlayerApi player, Vector3 teleportPosition, bool lerpOnRemote)
    {
        // Get head rotation => teleport => get head rotation again => calculate offset induced by teleport => corrective teleport.
        Quaternion playerRotation = player.GetRotation();
        Quaternion preHeadRotation = ProjectOntoYPlane(player.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).rotation);
        player.TeleportTo(teleportPosition, playerRotation, VRC_SceneDescriptor.SpawnOrientation.AlignPlayerWithSpawnPoint, lerpOnRemote);
        Quaternion postHeadRotation = ProjectOntoYPlane(player.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).rotation);
        Quaternion headRotationOffset = Quaternion.Inverse(postHeadRotation) * preHeadRotation;
        player.TeleportTo(teleportPosition, headRotationOffset * playerRotation, VRC_SceneDescriptor.SpawnOrientation.AlignPlayerWithSpawnPoint, lerpOnRemote);
    }
}
