using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace zachup100.MenuBoard
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class VRMenuBoardControlsDebugger : UdonSharpBehaviour
    {
        public MenuBoardNetworker networker;
        public MenuBoardControls controls;
        public MenuBoardSettings settings;
        public TMP_Text debugOut;
        private VRCPlayerApi LocalPlayer;
        private string output;

        void Start()
        {
            LocalPlayer = networker.GetLocalPlayer();
            output += "[VR MenuBoard Inputs]";
            output += "\n";
            output += "\nAreKeysHeld: {0}";
            output += "\nArePCKeysPressed: {1}";
            output += "\nAreVRKeysPressed: {2}";
            output += "\nDebouncing: {3}";
            output += "\n";
            output += "\nVR KeyCode 1 Held: {4}";
            output += "\n | Expected KeyCode: {5}";
            output += "\n | Expected Weight: {6}";
            output += "\n | Current Weight: {7}";
            output += "\nVR KeyCode 2 Held: {8}";
            output += "\n | Expected KeyCode: {9}";
            output += "\n | Expected Weight: {10}";
            output += "\n | Current Weight: {11}";
            output += "\nFirst Keybind Pressed: {12}";
            output += "\nLast Pressed: {13}";
            output += "\n";
            output += "\nMax window between keys: 1 second";
            output += "\nTime: {14}";

            debugOut.text = string.Format(output,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0,
                0
            );

            if (networker == null || controls == null || settings == null || debugOut == null)
            {
                gameObject.SetActive(false);
                return;
            }
        }

        void Update()
        {
            if (networker == null || controls == null || settings == null || debugOut == null) { return; }
            if (LocalPlayer == null || !LocalPlayer.IsValid()) { LocalPlayer = networker.GetLocalPlayer(); }
            bool UserInVR = LocalPlayer.IsUserInVR();

            bool AreKeysHeld = controls.AreKeysHeld();
            bool ArePCKeysPressed = controls.ArePCKeysPressed();
            bool AreVRKeysPressed = UserInVR && controls.AreVRKeysPressed();
            bool Debounce = controls.debounce;
            bool VRControlHeld1 = UserInVR && controls.IsVRControlHeld(settings.VRKeyCode, settings.VRControlWeight, MB_Vertical.Up, MB_Horizontal.Right);
            string KeyCodeName1 = controls.GetKeyCodeName(settings.VRKeyCode);
            float Weight1 = PositiveWeight(settings.VRKeyCode, settings.VRDirectionH, settings.VRDirectionV) ? settings.VRControlWeight : -settings.VRControlWeight;
            float AxisRaw1 = UserInVR ? Input.GetAxisRaw(settings.VRKeyCode.ToString()) : 0;
            bool VRControlHeld2 = UserInVR && controls.IsVRControlHeld(settings.VRKeyCode2, settings.VRControlWeight2, MB_Vertical.Up, MB_Horizontal.Right);
            string KeyCodeName2 = controls.GetKeyCodeName(settings.VRKeyCode2);
            float Weight2 = PositiveWeight(settings.VRKeyCode2, settings.VRDirectionH2, settings.VRDirectionV2) ? settings.VRControlWeight2 : -settings.VRControlWeight2;
            float AxisRaw2 = UserInVR ? Input.GetAxisRaw(settings.VRKeyCode2.ToString()) : 0;
            bool FirstKey = controls.firstKeyPressed;
            string LastPressed = controls.lastPressed.ToString();

            debugOut.text = string.Format(output,
                    AreKeysHeld,
                    ArePCKeysPressed,
                    AreVRKeysPressed,
                    Debounce,
                    VRControlHeld1,
                    KeyCodeName1,
                    Weight1,
                    AxisRaw1,
                    VRControlHeld2,
                    KeyCodeName2,
                    Weight2,
                    AxisRaw2,
                    FirstKey,
                    LastPressed,
                    Time.time
                );
        }

        private bool PositiveWeight(MB_VRKeyCode keycode, MB_Horizontal horizontal, MB_Vertical vertical)
        {
            bool IsHorizontal = controls.IsThumbstickHorizontal(keycode);
            bool IsVertical = controls.IsThumbstickVertical(keycode);
            if (IsHorizontal && horizontal == MB_Horizontal.Right) { return true; }
            if (IsVertical && vertical == MB_Vertical.Up) { return true; }
            return false;
        }
    }
}