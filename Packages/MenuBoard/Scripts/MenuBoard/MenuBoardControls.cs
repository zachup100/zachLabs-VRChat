using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardControls : UdonSharpBehaviour
{
    public MenuBoard Board;
    public MenuBoardSettings Settings;
    private MenuBoardNetworker Networker;
    private VRCPlayerApi LocalPlayer;
    public bool firstKeyPressed = false;
    public float lastPressed = 0.0f;
    public bool debounce = false;
    private GameObject self;

    void Start()
    {
        self = gameObject;
        if (Board == null) { 
            Debug.LogWarning("[MenuBoardControlls] Board is not set, toggling the MenuBoard will not work.");
            self.SetActive(false); // Disable's gameObject component to prevent error spamming from FixedUpdate
            return;
        }

        Settings = Board.GetSettings();
        if (Settings == null) { 
            Debug.LogWarning("[MenuBoardControlls] Unable to get Settings from MenuBoard, toggling the MenuBoard will not work.");
            self.SetActive(false); // Disable's gameObject component to prevent error spamming from FixedUpdate
            return;
        }

        Networker = Board.GetNetworker();
        if (Networker == null) { 
            Debug.LogWarning("[MenuBoardControlls] Unable to get Networker from MenuBoard, toggling the MenuBoard will not work.");
            self.SetActive(false); // Disable's gameObject component to prevent error spamming from FixedUpdate
            return;
        }

        LocalPlayer = Networker.GetLocalPlayer();
    }

    // Check every 1/60th of a second for input changes
    void Update()
    {
        if (!Board || !Settings) { return; }
        if (LocalPlayer == null)
        {
            LocalPlayer = Networker.GetLocalPlayer(); // Attempt to get LocalPlayer if none was found at Start
            if (LocalPlayer == null) { return; }
        }

        if (!debounce && AreKeysHeld())
        {
            debounce = true;
            if (Board.IsVisible())
            {
                Board.HideMenu();
            }
            else
            {
                Board.ShowMenu();
            }
        }
        else if (debounce && !AreKeysHeld())
        {
            debounce = false;
        }
    }

    public bool AreKeysHeld()
    {
        if (LocalPlayer == null || !LocalPlayer.IsValid()) { return false; }
        bool Success = LocalPlayer.IsUserInVR() && AreVRKeysPressed();
        if (!Success) { Success = ArePCKeysPressed(); }
        return Success;
    }

    public bool ArePCKeysPressed()
    {
        if (Settings.PCKeyCode == MB_PCKeyCode.None) { return false; }
        bool firstKey = Input.GetKey( (KeyCode)Settings.PCKeyCode );
        bool secondKey = Settings.PCKeyCode2 == MB_PCKeyCode.None || Input.GetKey( (KeyCode)Settings.PCKeyCode2 );
        return firstKey && secondKey;
    }

    public bool AreVRKeysPressed()
    {
        if (LocalPlayer == null || !LocalPlayer.IsValid() || !LocalPlayer.IsUserInVR()) { return false; } // added for external debugger
        if (Settings.VRKeyCode == MB_VRKeyCode.None) { return false; }

        if (Settings.VRKeyCode2 != MB_VRKeyCode.None) // Checking both keys
        {
            if (firstKeyPressed)
            {
                bool expired = (lastPressed + 1.0f) <= Time.time; // if 1 second has passed, set firstKeyPressed to false
                if (expired) { firstKeyPressed = false; }
            }

            if (!firstKeyPressed)
            {
                bool firstControl = IsVRControlHeld(Settings.VRKeyCode, Settings.VRControlWeight, Settings.VRDirectionV, Settings.VRDirectionH);
                firstKeyPressed = true;
                lastPressed = Time.time;
            }
            else
            {
                bool secondControl = IsVRControlHeld(Settings.VRKeyCode2, Settings.VRControlWeight2, Settings.VRDirectionV2, Settings.VRDirectionH2);
                if (secondControl) { firstKeyPressed = false; }
                return secondControl;
            }
        }
        else
        {
            return IsVRControlHeld(Settings.VRKeyCode, Settings.VRControlWeight, Settings.VRDirectionV, Settings.VRDirectionH);
        }

        return false;
    }

    public bool IsVRControlHeld(MB_VRKeyCode keycode, float targetWeight, MB_Vertical vertical, MB_Horizontal horizontal)
    {
        if (IsThumbstick(keycode))
        {
            float Direction = Input.GetAxisRaw( GetKeyCodeName(keycode) );
            if (IsThumbstickVertical(keycode))
            {
                return vertical == MB_Vertical.Up ? Direction >= targetWeight : Direction <= -targetWeight;
            }
            else if (IsThumbstickHorizontal(keycode))
            {
                return horizontal == MB_Horizontal.Right ? Direction >= targetWeight : Direction <= -targetWeight;
            }
        }
        else if (IsWeighted(keycode))
        {
            float Direction = Input.GetAxisRaw( GetKeyCodeName(keycode) );
            return Direction >= targetWeight;
        }
        else if (IsButton(keycode))
        {
            return Input.GetButton( GetKeyCodeName(keycode) );
        }

        return false;
    }

    public bool IsButton(MB_VRKeyCode keycode)
    {
        switch (keycode)
        {
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstick:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstick:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_Button1:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_Button2:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_Button3:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_Button4:
                return true;
            default:
                return false;
        }
    }

    public bool IsThumbstick(MB_VRKeyCode keycode)
    {
        return IsThumbstickHorizontal(keycode) || IsThumbstickVertical(keycode);
    }

    public bool IsThumbstickVertical(MB_VRKeyCode keycode)
    {
        switch (keycode)
        {
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstickVertical:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstickVertical:
                return true;
            default:
                return false;
        }
    }

    public bool IsThumbstickHorizontal(MB_VRKeyCode keycode)
    {
        switch (keycode)
        {
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstickHorizontal:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstickHorizontal:
                return true;
            default:
                return false;
        }
    }

    public bool IsWeighted(MB_VRKeyCode keycode)
    {
        switch (keycode)
        {
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstickHorizontal:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstickVertical:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstickHorizontal:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstickVertical:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryIndexTrigger:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryHandTrigger:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryIndexTrigger:
                return true;
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryHandTrigger:
                return true;
            default:
                return false;
        }
    }

    public string GetKeyCodeName(MB_VRKeyCode keycode)
    {
        switch (keycode)
        {
            case MB_VRKeyCode.Oculus_CrossPlatform_Button1:
                return "Oculus_CrossPlatform_Button1";
            case MB_VRKeyCode.Oculus_CrossPlatform_Button2:
                return "Oculus_CrossPlatform_Button2";
            case MB_VRKeyCode.Oculus_CrossPlatform_Button3:
                return "Oculus_CrossPlatform_Button3";
            case MB_VRKeyCode.Oculus_CrossPlatform_Button4:
                return "Oculus_CrossPlatform_Button4";
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryHandTrigger:
                return "Oculus_CrossPlatform_PrimaryHandTrigger";
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryIndexTrigger:
                return "Oculus_CrossPlatform_PrimaryIndexTrigger";
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstick:
                return "Oculus_CrossPlatform_PrimaryThumbstick";
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstickHorizontal:
                return "Oculus_CrossPlatform_PrimaryThumbstickHorizontal";
            case MB_VRKeyCode.Oculus_CrossPlatform_PrimaryThumbstickVertical:
                return "Oculus_CrossPlatform_PrimaryThumbstickVertical";
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryHandTrigger:
                return "Oculus_CrossPlatform_SecondaryHandTrigger";
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryIndexTrigger:
                return "Oculus_CrossPlatform_SecondaryIndexTrigger";
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstick:
                return "Oculus_CrossPlatform_SecondaryThumbstick";
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstickHorizontal:
                return "Oculus_CrossPlatform_SecondaryThumbstickHorizontal";
            case MB_VRKeyCode.Oculus_CrossPlatform_SecondaryThumbstickVertical:
                return "Oculus_CrossPlatform_SecondaryThumbstickVertical";
            default:
                return "None";
        }
    }
}
