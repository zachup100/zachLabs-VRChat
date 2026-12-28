using TMPro;
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardFramerate : UdonSharpBehaviour
{
    private TMP_Text Framerate;
    void Start() {
        Framerate = GetComponent<TMP_Text>();
        if (!Framerate) { return; }
        SendCustomEventDelayedSeconds(nameof(FramerateUpdate), 0.25f);
    }

    public void FramerateUpdate()
    {
        if (!Framerate) { return; }
        Framerate.text = $"{Mathf.Floor(1f/Time.smoothDeltaTime)} FPS";
        SendCustomEventDelayedSeconds(nameof(FramerateUpdate), 0.25f);
    }
}
