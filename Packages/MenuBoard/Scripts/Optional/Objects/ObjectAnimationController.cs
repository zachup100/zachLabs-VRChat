using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ObjectAnimationController : UdonSharpBehaviour
{
    public MenuBoard board;
    public GameObject targetProp;
    [Range(0.05f, 2.0f)]
    public float playbackSpeed = 1.0f;
    public string track;
    private MenuBoardNetworker networker;
    private Animator animator;
    private bool paused = false;

    void Start()
    {
        networker = board.GetNetworker();
        
        if (targetProp == null)
        {
            Debug.Log("[ObjectAnimationController] No object defined");
            return;
        }
        
        animator = targetProp.GetComponent<Animator>();
        if (animator == null)
        {
            Debug.Log("[ObjectAnimationController] Animator not on targetProp");
            return;
        }
        
        if (track.Length == 0)
        {
            Debug.Log("[ObjectAnimationController] Track value is empty!");
            return;
        }
    }

    public void PlayTrack()
    {
        if (track.Length == 0) { return; }
        Debug.Log("PlayTrack()");
        if (paused) { paused = false; }

        animator.speed = playbackSpeed;
        animator.Play(track, 0, 0f);
    }

    public void PauseTrack()
    {
        if (track.Length == 0) { return; }
        Debug.Log("PauseTrack()");
        paused = !paused;
        animator.speed = paused ? 0.0f : playbackSpeed;
    }

    public void ResetTrack()
    {
        if (track.Length == 0) { return; }
        Debug.Log("ResetTrack()");
        paused = false;
        animator.speed = 0.0f;
        animator.Play(track, 0, 0f);
    }

    public void _PlayTrack() 
    {
        if (track.Length == 0) { return; }
        networker.UpdateObjectAnimation(targetProp, track, MB_Playback.Play);
    }

    public void _PauseTrack()
    {
        if (track.Length == 0) { return; }
        networker.UpdateObjectAnimation(targetProp, track, MB_Playback.Pause);
    }

    public void _ResetTrack()
    {
        if (track.Length == 0) { return; }
        networker.UpdateObjectAnimation(targetProp, track, MB_Playback.Reset);
    }
}
