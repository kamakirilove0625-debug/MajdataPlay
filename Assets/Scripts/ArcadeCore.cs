using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MajdataPlay.CustomModes
{
    public enum ArcadeModeType
    {
        Normal,
        Course,
        Kaleidxscope,
        Freedom,
        Otomodachi,
        Chiho
    }

    [Serializable]
    public class ArcadeSaveData
    {
        public bool isAimeRegistered = false;
        public string aimeCode = "00000000000000000000";
        public string playerName = "GUEST";
        public int deluxeRating = 0;
        public int mileBalance = 600;
        public int multiTickets = 0;
        public string currentClass = "B5";
        public int currentCP = 0;
        public int season29SP = 0;
        public string selectedChiho = "でらっくすちほー";
        public float chihoDistanceKm = 0f;
        public int totalPlayCount = 0;
    }

    public class ArcadeCore : MonoBehaviour
    {
        public static ArcadeCore Instance { get; private set; }
        public ArcadeModeType currentMode = ArcadeModeType.Normal;
        public ArcadeSaveData save = new ArcadeSaveData();

        private string SavePath => Path.Combine(Application.persistentDataPath, "arcade_core_save.json");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeCore");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeCore>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public void Save()
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(save, true));
        }

        public void Load()
        {
            if (File.Exists(SavePath))
            {
                save = JsonUtility.FromJson<ArcadeSaveData>(File.ReadAllText(SavePath)) ?? new ArcadeSaveData();
            }
        }
    }
}
