using UdonSharp;
using UnityEngine;

public enum MBDebugDisplayLevel
    {
        None,
        All,
        Info,
        Warn,
        Error,
    }


[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MenuBoardDebugger : UdonSharpBehaviour
{
    public MBDebugDisplayLevel MinimumDisplayLevel = MBDebugDisplayLevel.All;

    public void Info(UdonSharpBehaviour Caller, string Message)
    {
        if (!ShouldDisplay(MBDebugDisplayLevel.Info)) { return; }
        string CallerSourcePath = Caller.gameObject ? GetGameObjectPath(Caller.gameObject) : "Unknown";
        Debug.Log($"[Info] [<color=#47a9ff>{Caller.GetUdonTypeName()}</color>] {Message}\nSource: {CallerSourcePath}");
    }

    public void Warn(UdonSharpBehaviour Caller, string Message)
    {
        if (!ShouldDisplay(MBDebugDisplayLevel.Warn)) { return; }
        string CallerSourcePath = Caller.gameObject ? GetGameObjectPath(Caller.gameObject) : "Unknown";
        Debug.LogWarning($"<color=#ff9f0f>[Warn]</color> [<color=#47a9ff>{Caller.GetUdonTypeName()}</color>] <color=#ffb547>{Message}</color>\n<color=#ffcf87>Source: {CallerSourcePath}</color>");
    }

    public void Error(UdonSharpBehaviour Caller, string Message, bool Override = false)
    {
        if (!ShouldDisplay(MBDebugDisplayLevel.Error, Override)) { return; }
        string CallerSourcePath = Caller.gameObject ? GetGameObjectPath(Caller.gameObject) : "Unknown";
        Debug.LogError($"<color=#ff5947>[ERROR] [<color=#47a9ff>{Caller.GetUdonTypeName()}</color>] {Message}</color>\n<color=#ff8c7f>Source: {CallerSourcePath}</color>");
    }

    public static string GetGameObjectPath(GameObject Object)
    {
        string Path = $"/{Object.name}";
        while (Object.transform.parent != null)
        {
            Object = Object.transform.parent.gameObject;
            Path = $"/{Object.name}{Path}";
        }
        return Path;
    }

    public bool ShouldDisplay(MBDebugDisplayLevel Level, bool Override = false)
    {
        return Override || Level == MBDebugDisplayLevel.All || (int)Level >= (int)MinimumDisplayLevel;
    }
}
