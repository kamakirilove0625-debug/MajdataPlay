using UnityEngine;

namespace MajdataPlay.CustomModes
{
    public static class ArcadeAutoBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeCustomModes()
        {
            if (ArcadeModeManager.Instance != null) return;

            GameObject bootObj = new GameObject("CustomArcadeModeRoot");
            Object.DontDestroyOnLoad(bootObj);

            bootObj.AddComponent<ArcadeModeManager>();
            bootObj.AddComponent<ArcadeModeUIController>();
            bootObj.AddComponent<ArcadeSceneHook>();
        }
    }
}
