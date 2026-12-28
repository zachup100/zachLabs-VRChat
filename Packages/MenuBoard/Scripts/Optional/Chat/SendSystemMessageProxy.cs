using TMPro;
using UdonSharp;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SendSystemMessageProxy : UdonSharpBehaviour
{
    public ChatNetworker Networker;
    public TMP_InputField InputField;

    public void OnClicked()
    {
        if (Networker == null) { return; }
        if (InputField == null) { return; }
        if (InputField.text.Length > 0)
        {
            string message = InputField.text;
            InputField.text = "";
            Networker.SendSystemMessage(message);
        }
    }
}