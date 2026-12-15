using UnityEngine;

// Release-build cleanup: no console logging, no on-screen debug.
public static class BuildSetup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
#if !UNITY_EDITOR
        Debug.unityLogger.logEnabled = false;
        Debug.unityLogger.filterLogType = LogType.Error;
#endif
        QualitySettings.vSyncCount = 0;
        if (Application.targetFrameRate <= 0) Application.targetFrameRate = 144;
    }
}
