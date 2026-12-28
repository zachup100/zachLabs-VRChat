using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ChatDiceRollProxy : UdonSharpBehaviour
{
    public ChatDiceRoll DiceRoll;
    public TMP_InputField InputField;
    public bool HasCooldown = true;
    [Range(0, 300)]
    public int CooldownTime = 2;
    private int CurrentRoll = 20;
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
    }

    public void OnClicked()
    {
        button.interactable = false;
        DiceRoll.DiceRoll(CurrentRoll);
        SendCustomEventDelayedSeconds(nameof(EnableButton), CooldownTime);
    }

    public void OnValueChanged()
    {
        if (int.TryParse(InputField.text, out int result))
        {
            CurrentRoll = Mathf.Clamp(result, 1, 100);
            InputField.text = CurrentRoll.ToString();
        }
        else
        {
            InputField.text = CurrentRoll.ToString();
        }
    }

    public void EnableButton()
    {
        button.interactable = true;
    }
}
