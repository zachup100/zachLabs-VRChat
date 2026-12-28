using UdonSharp;

namespace zachup100.MenuBoard
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class MenuBoardVoiceControlProxy : UdonSharpBehaviour
    {
        public MenuBoardVoiceControl voiceControl;
        public MB_VoiceLevel voiceLevel = MB_VoiceLevel.Normal;
        void Start() { }
        public void OnClicked() { voiceControl.SetVoiceLevel(voiceLevel); }
    }
}