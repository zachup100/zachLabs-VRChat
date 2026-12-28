using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class EnsureZero : UdonSharpBehaviour
{
    void Start()
    {
        transform.position = new Vector3();
        transform.rotation = new Quaternion();
    }
}
