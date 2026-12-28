using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardUtilities : UdonSharpBehaviour
{
    void Start() { }

    public GameObject[] AddToArray(GameObject[] input, GameObject source)
    {
        GameObject[] resizedArray = new GameObject[input.Length + 1];
        for (int i=0; i < input.Length; i++) resizedArray[i] = input[i];
        resizedArray[input.Length] = source;
        return resizedArray;
    }

    public VRCPlayerApi[] AddToArray(VRCPlayerApi[] input, VRCPlayerApi source)
    {
        VRCPlayerApi[] resizedArray = new VRCPlayerApi[input.Length + 1];
        for (int i=0; i < input.Length; i++) resizedArray[i] = input[i];
        resizedArray[input.Length] = source;
        return resizedArray;
    }

    public string Truncate(string String, int MaxLength)
    {
        if (String.Length <= MaxLength) return String;
        return String.Substring(0, MaxLength);
    }
}
