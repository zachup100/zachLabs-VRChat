using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class VRInputDebugger : UdonSharpBehaviour
{
    public TMP_Text debugOut;

    private string output = "";
    private VRCPlayerApi LocalPlayer;
    
    void Start()
    {
        output += "[VRInputDebugger]";
        output += "\n";
        output += "\nLeft Grip: {0}";
        output += "\nLeft Trigger: {1}";
        output += "\nLeft Thumbstick Click: {2}";
        output += "\nRight Grip: {3}";
        output += "\nRight Trigger: {4}";
        output += "\nRight Thumbstick Click: {5}";
        output += "\nButtonA: {6}";
        output += "\nButtonB: {7}";
        output += "\nButtonX: {8}";
        output += "\nButtonY: {9}";
        output += "\n";
        output += "\nLeft Thumbstick:";
        output += "\n - Horizontal: ({10})";
        output += "\n - Vertical: ({11})";
        output += "\nRight Thumbstick:";
        output += "\n - Horizontal: ({12})";
        output += "\n - Vertical: ({13})";

        debugOut.text = string.Format(output, false, false, false, false, false, false, false, false, false, false, 0.0f, 0.0f, 0.0f, 0.0f ); 
        LocalPlayer = Networking.LocalPlayer;
    }

    void Update()
    {
        if (LocalPlayer == null || !LocalPlayer.IsValid() || !LocalPlayer.IsUserInVR()) { return; }
        debugOut.text = string.Format(output,
           Input.GetButton("Oculus_CrossPlatform_SecondaryHandTrigger"),
           Input.GetButton("Oculus_CrossPlatform_SecondaryIndexTrigger"),
           Input.GetButton("Oculus_CrossPlatform_SecondaryThumbstick"),
           Input.GetButton("Oculus_CrossPlatform_PrimaryHandTrigger"),
           Input.GetButton("Oculus_CrossPlatform_PrimaryIndexTrigger"),
           Input.GetButton("Oculus_CrossPlatform_PrimaryThumbstick"),
           Input.GetButton("Oculus_CrossPlatform_Button1"),
           Input.GetButton("Oculus_CrossPlatform_Button2"),
           Input.GetButton("Oculus_CrossPlatform_Button3"),
           Input.GetButton("Oculus_CrossPlatform_Button4"),
           Input.GetAxisRaw("Oculus_CrossPlatform_SecondaryThumbstickHorizontal"), Input.GetAxisRaw("Oculus_CrossPlatform_SecondaryThumbstickVertical"),
           Input.GetAxisRaw("Oculus_CrossPlatform_PrimaryThumbstickHorizontal"), Input.GetAxisRaw("Oculus_CrossPlatform_PrimaryThumbstickVertical")
        ); 
    }

}