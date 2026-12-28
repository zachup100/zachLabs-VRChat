using UdonSharp;

namespace zachup100.MenuBoard
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class MenuBoardVoiceControl : UdonSharpBehaviour
    {
        public MenuBoardNetworker networker;
        void Start() { }
        public void OnResetClicked() { SetVoiceLevel(MB_VoiceLevel.Normal); }
        public void SetVoiceLevel(MB_VoiceLevel voiceLevel) { networker.SetVoiceLevel(voiceLevel); }
    }
}