using UnityEngine;

public enum MB_PCKeyCode
{
    None = -1,
    Tab = 9,
    Space = 32,
    LeftControl = 306,
    LeftShift = 304,
    RightControl = 305,
    RightShift = 303,
    A = 97,
    D = 100,
    E = 101,
    F = 102,
    G = 103,
    Q = 113,
    S = 115,
    T = 116,
    W = 119,
}

public enum MB_VRKeyCode
{
    None,
    [InspectorName("Left Grip")] Oculus_CrossPlatform_SecondaryHandTrigger,
    [InspectorName("Left Trigger")] Oculus_CrossPlatform_SecondaryIndexTrigger,
    [InspectorName("Left Thumbstick Click")] Oculus_CrossPlatform_SecondaryThumbstick,
    [InspectorName("Right Grip")] Oculus_CrossPlatform_PrimaryHandTrigger,
    [InspectorName("Right Trigger")] Oculus_CrossPlatform_PrimaryIndexTrigger,
    [InspectorName("Right Thumbstick Click")] Oculus_CrossPlatform_PrimaryThumbstick,
    [InspectorName("ButtonA")] Oculus_CrossPlatform_Button1,
    [InspectorName("ButtonB")] Oculus_CrossPlatform_Button2,
    [InspectorName("ButtonX")] Oculus_CrossPlatform_Button3,
    [InspectorName("ButtonY")] Oculus_CrossPlatform_Button4,
    [InspectorName("Left Thumbstick Horizontal")] Oculus_CrossPlatform_PrimaryThumbstickHorizontal,
    [InspectorName("Left Thumbstick Vertical")] Oculus_CrossPlatform_PrimaryThumbstickVertical,
    [InspectorName("Right Thumbstick Horizontal")] Oculus_CrossPlatform_SecondaryThumbstickHorizontal,
    [InspectorName("Right Thumbstick Vertical")] Oculus_CrossPlatform_SecondaryThumbstickVertical,
}

public enum MB_Horizontal { Left, Right }
public enum MB_Vertical { Up, Down }

public enum MB_Playback
{
    Play,
    Pause,
    Reset
}

public enum MB_ObjectToggleType
{
    activeState,
    Position,
    Transform,
}

public enum MB_VoiceLevel
{
    Whisper,
    Normal,
    Shout,
    Global
}

public enum MB_LocationType
{
    GameObject,
    Transform
}

public enum MenuBoardScale
{
    Small,
    Normal,
    Large
}

public enum MB_ChatChannel
{
    Global,
    Local,
    Staff,
    System
}