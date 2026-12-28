using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ChatDiceRoll : UdonSharpBehaviour
{
    public MenuBoardNetworker Networker;
    public ChatNetworker ChatNetworker;
    [TextArea]
    public string DiceRollFormat = "<i>{DisplayName} rolled a D{HighRoll} and landed on {Rolled}</i>";

    void Start() { }

    public void DiceRoll(int highRoll)
    {
        VRCPlayerApi LocalPlayer = Networker.GetLocalPlayer();
        int rolled = Random.Range(1, highRoll);
        string message = DiceRollFormat
            .Replace("{DisplayName}", LocalPlayer.displayName)
            .Replace("{HighRoll}", highRoll.ToString())
            .Replace("{Rolled}", rolled.ToString());
        ChatNetworker.SendSystemMessage(message);
    }
}
