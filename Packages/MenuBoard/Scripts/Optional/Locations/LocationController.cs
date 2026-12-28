using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class LocationController : UdonSharpBehaviour
{
    public MenuBoard Board;
    public MB_LocationType LocationType = MB_LocationType.GameObject;
    public GameObject ObjectLocation;
    public Transform TransformLocation;
    private bool _Ready = false;
    private MenuBoardNetworker Networker;
    private MenuBoardDebugger Debugger;
    private GameObject self;

    void Start()
    {
        self = gameObject;
        if (!Board) { Debug.LogError($"[{name}] [{self.name}] Property 'Board' is not assigned. This Location will not work."); return; }
        Networker = Board.GetNetworker();
        if (!Networker) { Debug.LogError($"[{name}] [{self.name}] Failed to get Networker from MenuBoard. This Location will not work."); return; }
        Debugger = Board.GetDebugger();

        bool IsValid = (LocationType == MB_LocationType.GameObject && ObjectLocation) ||
                    (LocationType == MB_LocationType.Transform && TransformLocation);

        if (!IsValid) { Debugger.Error(this, $"[{self.name}] Location is not properly defined. This Location will not work. "); return; }
        _Ready = true;
    }

    public void Teleport()
    {
        if (!_Ready) { return; }

        Vector3 position = LocationType == MB_LocationType.GameObject ? ObjectLocation.transform.position
                        : LocationType == MB_LocationType.Transform ? TransformLocation.position
                        : Vector3.zero;

        Networker.ClientTeleport(position);
    }
}
