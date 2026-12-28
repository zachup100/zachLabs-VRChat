using UdonSharp;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class NotesPageHelper : UdonSharpBehaviour
{
    public bool Enabled = true;
    public NotesController controller;
    public int pageId = 1;
    public string noteStorage;
    public bool storageLoaded = false;
    void Start() { if (!Enabled) { Button button = GetComponent<Button>(); button.interactable = false; } }
    public void OnClicked() { controller.LoadPage(this, pageId); }
}