using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MajdataPlay.CustomModes
{
    public enum CustomGameMode
    {
        Normal,
        Course,         // 段位認定
        Kaleidxscope,   // カレイドスコープ
        Freedom,        // フリーダムモード
        Otomodachi,     // オトモダチ対戦 (シーズン29仕様)
        Chiho           // ちほー進行
    }

    [Serializable]
    public class CourseRule
    {
        public string courseName;
        public List<string> songTitles = new List<string>();
        public int initialLife;
        public int greatDamage;
        public int goodDamage;
        public int missDamage;
        public int clearRecovery;
        public bool failImmediatelyOnZero;
        public bool criticalOnlyDamage; // カレイドスコープ最終章ギミック用
    }

    [Serializable]
    public class PlayerCustomSaveData
    {
        // オトモダチ対戦 (シーズン29)
        public string currentClass = "B5";
        public int currentCP = 0;
        public int season29SP = 0;
        public bool unlockedSeason29Song = false; // 300SP報酬: 居並ぶ穀物と溜息まじりの運送屋

        // ちほー進行
        public string currentChihoName = "自作ちほー1";
        public float chihoDistanceKm = 0f;
        public int tickets15x = 1; // 1.5倍チケット所持数
    }

    public class ArcadeModeManager : MonoBehaviour
    {
        public static ArcadeModeManager Instance { get; private set; }

        [Header("現在のモード状態")]
        public CustomGameMode currentMode = CustomGameMode.Normal;
        public PlayerCustomSaveData saveData = new PlayerCustomSaveData();

        // 段位・カレイドスコープ用
        public CourseRule activeCourse;
        public int currentTrackIndex = 0;
        public int currentLife = 0;
        public bool isCourseFailed = false;

        // フリーダムモード用
        public float freedomRemainingSeconds = 600f; // 10分 (パス時は720f)
        public bool isFreedomTimerRunning = false;

        // オトモダチ対戦用
        public float targetRivalAchievement = 100.0000f;
        public bool isBossBattle = false;

        private string SaveFilePath => Path.Combine(Application.persistentDataPath, "custom_arcade_save.json");

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadSaveData();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            // フリーダムモードのタイマー進行
            if (currentMode == CustomGameMode.Freedom && isFreedomTimerRunning)
            {
                if (freedomRemainingSeconds > 0f)
                {
                    freedomRemainingSeconds -= Time.deltaTime;
                    if (freedomRemainingSeconds <= 0f)
                    {
                        freedomRemainingSeconds = 0f;
                        // 0:00になっても現在プレイ中の曲は最後まで遊べる
                    }
                }
            }
        }

        // ==========================================
        // 1. 段位認定 & 2. カレイドスコープ 処理
        // ==========================================
        public void StartCourseOrKaleidx(CourseRule rule, bool isKaleidx)
        {
            currentMode = isKaleidx ? CustomGameMode.Kaleidxscope : CustomGameMode.Course;
            activeCourse = rule;
            currentTrackIndex = 0;
            currentLife = rule.initialLife;
            isCourseFailed = false;
        }

        // ノーツ判定時に呼び出す
        public void OnNoteJudged(string judgeType)
        {
            if (currentMode != CustomGameMode.Course && currentMode != CustomGameMode.Kaleidxscope) return;
            if (isCourseFailed) return;

            int damage = 0;
            switch (judgeType)
            {
                case "PERFECT":
                    if (activeCourse.criticalOnlyDamage) damage = 1; // カレイドスコープ後半ギミック
                    break;
                case "GREAT":
                    damage = activeCourse.greatDamage;
                    break;
                case "GOOD":
                    damage = activeCourse.goodDamage;
                    break;
                case "MISS":
                    damage = activeCourse.missDamage;
                    break;
            }

            if (damage > 0)
            {
                currentLife = Mathf.Max(0, currentLife - damage);
                if (currentLife == 0 && activeCourse.failImmediatelyOnZero)
                {
                    isCourseFailed = true;
                    // ここに強制終了（リザルト/閉店画面へ遷移）のフックを接続
                }
            }
        }

        // 1曲終了時に呼び出す（戻り値: trueなら次の曲へ進む）
        public bool OnCourseTrackFinished()
        {
            if (isCourseFailed) return false;

            currentTrackIndex++;
            if (currentTrackIndex < activeCourse.songTitles.Count)
            {
                // カレイドスコープは回復なし、段位は規定値回復
                if (currentMode == CustomGameMode.Course)
                {
                    currentLife = Mathf.Min(activeCourse.initialLife, currentLife + activeCourse.clearRecovery);
                }
                return true;
            }
            return false; // 全曲終了（合格判定へ）
        }

        // ==========================================
        // 3. フリーダムモード 処理
        // ==========================================
        public void StartFreedomMode(bool usePass)
        {
            currentMode = CustomGameMode.Freedom;
            freedomRemainingSeconds = usePass ? 720f : 600f;
            isFreedomTimerRunning = true;
        }

        public bool CanQuickRetry(float songLengthSeconds)
        {
            // 残り0秒、またはロング曲で残り120秒未満はクイックリトライ不可
            if (freedomRemainingSeconds <= 0f) return false;
            if (songLengthSeconds >= 180f && freedomRemainingSeconds < 120f) return false;
            return true;
        }

        // ==========================================
        // 4. オトモダチ対戦 (シーズン29仕様) 処理
        // ==========================================
        public void ProcessOtomodachiResult(float playerAchievement)
        {
            bool isWin = playerAchievement >= targetRivalAchievement;
            int cpDelta = 0;

            if (isWin)
            {
                cpDelta = isBossBattle ? 10 : 3;
                saveData.season29SP += 20; // 勝利SP加算
            }
            else
            {
                cpDelta = saveData.currentClass.StartsWith("B") ? 0 : -1;
                saveData.season29SP += 10; // 参加SP加算
            }

            saveData.currentCP = Mathf.Max(0, saveData.currentCP + cpDelta);

            // シーズン29報酬判定 (300SP)
            if (saveData.season29SP >= 300 && !saveData.unlockedSeason29Song)
            {
                saveData.unlockedSeason29Song = true;
            }

            SaveData();
        }

        // ==========================================
        // 5. ちほー進行 処理
        // ==========================================
        public float AddChihoDistance(bool isFullCombo, bool isAllPerfect, bool isBonusSong, bool use15xTicket)
        {
            float baseMemberKm = 12f; // リーダー4km + とくい2km×4枠の最大構成
            float playBonus = isAllPerfect ? 3f : (isFullCombo ? 2f : 0f);
            float songBonus = isBonusSong ? 2f : 0f;
            float multiplier = (use15xTicket && saveData.tickets15x > 0) ? 1.5f : 1.0f;

            if (multiplier > 1.0f) saveData.tickets15x--;

            float gainedKm = (baseMemberKm + playBonus + songBonus) * multiplier;
            saveData.chihoDistanceKm += gainedKm;
            SaveData();
            return gainedKm;
        }

        // ==========================================
        // セーブ・ロード
        // ==========================================
        public void SaveData()
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(SaveFilePath, json);
        }

        public void LoadSaveData()
        {
            if (File.Exists(SaveFilePath))
            {
                string json = File.ReadAllText(SaveFilePath);
                saveData = JsonUtility.FromJson<PlayerCustomSaveData>(json);
            }
        }
    }
}
