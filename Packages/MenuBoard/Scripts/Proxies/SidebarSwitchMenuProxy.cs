using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SidebarSwitchMenuProxy : UdonSharpBehaviour
{
    public MenuBoard menuBoard;
    public GameObject targetBoard;

    void Start() { }

    public void OnClicked()
    {
        if (menuBoard)
        {
            if (targetBoard) { menuBoard.SwitchMenu(targetBoard); }
            else
            {
                Debug.LogWarning(string.Format("[SidebarSwitchMenuProxy] targetBoard is not assigned for Sidebar child GameObject: '{0}'", gameObject.name));
            }
        }
        else
        {
            Debug.LogWarning(string.Format("[SidebarSwitchMenuProxy] MenuBoard is not assigned. Switching menus will not work for: '{0}'", gameObject.name));
        }
    }
}