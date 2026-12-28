using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardMovementControl : UdonSharpBehaviour
{
    public Slider Slider;
    public TMP_Text ValueLabel;
    public MBMovementType MovementType = MBMovementType.Walk;
    [Range(0, 10)] public float DefaultValue = 1.0f;
    [Range(0, 10)] public float MinimumValue = 0.1f;
    [Range(0, 10)] public float MaximumValue = 5.0f;
    private VRCPlayerApi LocalPlayer;

    void Start()
    {
        LocalPlayer = Networking.LocalPlayer;
        if (!Slider) { return; }
        Slider.value = DefaultValue;
        Slider.minValue = MinimumValue;
        Slider.maxValue = MaximumValue;
        _on_value_changed();
    }

    public void _on_value_changed() {
        if (LocalPlayer == null || !LocalPlayer.IsValid()) {
            LocalPlayer = Networking.LocalPlayer;
            if (LocalPlayer == null || !LocalPlayer.IsValid()) { return; }
        }
        
        switch (MovementType)
        {
            case MBMovementType.Walk:     LocalPlayer.SetWalkSpeed(Slider.value);        break;
            case MBMovementType.Run:      LocalPlayer.SetRunSpeed(Slider.value);         break;
            case MBMovementType.Strafe:   LocalPlayer.SetStrafeSpeed(Slider.value);      break;
            case MBMovementType.Jump:     LocalPlayer.SetJumpImpulse(Slider.value);      break;
            case MBMovementType.Gravity:  LocalPlayer.SetGravityStrength(Slider.value);  break;
            default: break;
        }

        if (!ValueLabel) { return; }
        ValueLabel.text = ( Mathf.Floor(Slider.value * 100) / 100 ).ToString();
    }

    public void _on_reset_clicked()
    {
        if (!Slider) { return; }
        Slider.value = DefaultValue;
    }
}

public enum MBMovementType
{
    [InspectorName("Walk Speed")] Walk,
    [InspectorName("Run Speed")] Run,
    [InspectorName("Strafe Speed")] Strafe,
    [InspectorName("Jump Impulse")] Jump,
    [InspectorName("Gravity Strength")] Gravity,
    [InspectorName("Noclip Speed")] Noclip,
}