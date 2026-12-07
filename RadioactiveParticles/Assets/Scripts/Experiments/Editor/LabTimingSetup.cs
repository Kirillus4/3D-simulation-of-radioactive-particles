using UnityEditor;
using UnityEngine;

public static class LabTimingSetup
{
    [InitializeOnLoadMethod]
    private static void EnableFrameTimings()
    {
        string key = "FluxLab.FrameTimingSetup." + Application.dataPath;
        if (EditorPrefs.GetBool(key))
            return;

        PlayerSettings.enableFrameTimingStats = true;
        EditorPrefs.SetBool(key, true);
    }
}
