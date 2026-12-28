using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardPermissionNode : UdonSharpBehaviour
{
    private MenuBoardSettings settings;
    public MenuBoard board;
    public bool Enabled = false;
    public bool HideObject = false;
    void Start() {}

    void OnEnable()
    {
        // If the node is not enabled
        if (!Enabled) { return; }
        // If the menuBoard is not set
        if (board == null) {
            Debug.LogWarning(string.Format("[MenuBoardPermissionNode] MenuBoard is not assigned. This may be unintended! Object Name: {0}", gameObject.name));
            return;
        }

        if (settings == null) { settings = board.GetSettings(); }
        // Edge case if boardSettings is not assigned
        if (settings == null) {
            Debug.LogWarning(string.Format("[MenuBoardPermissionNode] MenuBoardSettings is not assigned. This may be unintended! Object Name: {0}", gameObject.name));
            return;
        }
        // If Permissions are not enabled in boardSettings
        if (!settings.EnablePermissions) { return; }
        Refresh();
    }

    public void Refresh()
    {
        // If the node is not enabled
        if (!Enabled) { return; }
        if (board == null) { return; }
        if (settings == null) { settings = board.GetSettings(); }
        if (settings == null) { return; }
        if (!settings.EnablePermissions) { return; }
        bool IsPermitted = board.IsPermitted();
        
        Button button = GetComponent<Button>();
        if (button) {
            button.interactable = IsPermitted;
            if (HideObject && !IsPermitted) { gameObject.SetActive(false); }
        }
        
        Slider slider = GetComponent<Slider>();
        if (slider) {
            slider.interactable = IsPermitted;
            if (HideObject && IsPermitted) { gameObject.SetActive(false); }
        }

        if (IsWorldObject(transform) && IsPermitted) { CheckColliders(); }
    }

    private void CheckColliders()
    {
        DisableColliders(transform);
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (IsWorldObject(child)) { DisableColliders(child); }

            for (int i2 = 0; i2 < transform.childCount; i2++)
            {
                Transform child2 = transform.GetChild(i2);
                if (IsWorldObject(child2)) { DisableColliders(child2); }
            }
        }
    }

    private bool IsWorldObject(Transform _object)
    {
        BoxCollider collider1 = _object.GetComponent<BoxCollider>();
        if (collider1) return true;
        CapsuleCollider collider2 = _object.GetComponent<CapsuleCollider>();
        if (collider2) return true;
        MeshCollider collider3 = _object.GetComponent<MeshCollider>();
        if (collider3) return true;
        SphereCollider collider4 = _object.GetComponent<SphereCollider>();
        if (collider4) return true;
        return false;
    }

    private void DisableColliders(Transform _object)
    {
        BoxCollider collider1 = _object.GetComponent<BoxCollider>();
        if (collider1)
        {
            collider1.isTrigger = true;
            if (HideObject) { _object.gameObject.SetActive(false); }
        }
        CapsuleCollider collider2 = _object.GetComponent<CapsuleCollider>();
        if (collider2)
        {
            collider2.isTrigger = true;
            if (HideObject) { _object.gameObject.SetActive(false); }
        }
        MeshCollider collider3 = _object.GetComponent<MeshCollider>();
        if (collider3)
        {
            collider3.isTrigger = true;
            if (HideObject) { _object.gameObject.SetActive(false); }
        }
        SphereCollider collider4 = _object.GetComponent<SphereCollider>();
        if (collider4)
        {
            collider4.isTrigger = true;
            if (HideObject) { _object.gameObject.SetActive(false); }
        }
    }
}
