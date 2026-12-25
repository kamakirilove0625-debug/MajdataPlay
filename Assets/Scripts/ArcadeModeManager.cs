using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        public bool criticalOnlyDamage;
    }

    [Serializable]
    public class SongRatingRecord
    {
        public string songTitle;
        public float chartConstant;
        public float achievement;
        public string rankName;
        public int ratingValue;
        public bool isNewSong;
    }

    [Serializable]
    public class PlayerCustomSaveData
    {
        // 疑似Aime登録データ
        public bool isAimeRegistered = false;
        public string aimeAccessCode = "00000000000000000000";
        public string playerName = "GUEST";

        // でらっくすレーティング（新曲枠15 + 旧曲枠35）
        public int totalDeluxeRating = 0;
        public List<SongRatingRecord> newSongsTop15 = new List<SongRatingRecord>();
        public List<SongRatingRecord> oldSongsTop35 = new List<SongRatingRecord>();

        // オトモダチ対戦 (シーズン29)
        public string currentClass = "B5";
        public int currentCP = 0;
        public int season29SP = 0;
        public bool unlockedSeason29Song = false;

        // ちほー進行
        public string currentChihoName = "自作ちほー1";
        public float chihoDistanceKm = 0f;
        public int tickets15x = 1;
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
        public float freedomRemainingSeconds = 600f;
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
            if (currentMode == CustomGameMode.Freedom && isFreedomTimerRunning)
            {
                if (freedomRemainingSeconds > 0f)
                {
                    freedomRemainingSeconds -= Time.deltaTime;
                    if (freedomRemainingSeconds <= 0f)
                    {
                        freedomRemainingSeconds = 0f;
                    }
                }
            }
        }

        // ==========================================
        // 疑似Aimeカード登録・表示フォーマット
        // ==========================================
        public void RegisterAime(string code20Digits, string name)
        {
            string digitsOnly = new string(code20Digits.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 20)
            {
                digitsOnly = digitsOnly.PadRight(20, '0');
            }
            else if (digitsOnly.Length > 20)
            {
                digitsOnly = digitsOnly.Substring(0, 20);
            }

            saveData.isAimeRegistered = true;
            saveData.aimeAccessCode = digitsOnly;
            saveData.playerName = string.IsNullOrWhiteSpace(name) ? "ｍａｉｍａｉ" : name;
            SaveData();
        }

        public string GetFormattedAimeCode()
        {
            string c = saveData.aimeAccessCode;
            if (string.IsNullOrEmpty(c) || c.Length < 20) return "0000 0000 0000 0000 0000";
            return $"{c.Substring(0, 4)} {c.Substring(4, 4)} {c.Substring(8, 4)} {c.Substring(12, 4)} {c.Substring(16, 4)}";
        }

        // ==========================================
        // でらっくすレーティング公式計算式
        // ==========================================
        public int RecordSongRating(string songTitle, float chartConstant, float achievement, bool isNewSong)
        {
            // 達成率は最大100.5000%まで計算に使用
            float cappedAch = Mathf.Min(100.5000f, Mathf.Max(0f, achievement));
            GetRankAndFactor(cappedAch, out string rankName, out float factor);

            // 単曲レート = floor(定数 * (達成率 / 100) * ランク係数)
            int singleRate = Mathf.FloorToInt(chartConstant * (cappedAch / 100f) * factor);

            var targetList = isNewSong ? saveData.newSongsTop15 : saveData.oldSongsTop35;
            int maxSlots = isNewSong ? 15 : 35;

            var existing = targetList.FirstOrDefault(x => x.songTitle == songTitle);
            if (existing != null)
            {
                if (singleRate > existing.ratingValue)
                {
                    existing.achievement = achievement;
                    existing.rankName = rankName;
                    existing.ratingValue = singleRate;
                }
            }
            else
            {
                targetList.Add(new SongRatingRecord
                {
                    songTitle = songTitle,
                    chartConstant = chartConstant,
                    achievement = achievement,
                    rankName = rankName,
                    ratingValue = singleRate,
                    isNewSong = isNewSong
                });
            }

            // レート降順でソートし上限枠まで保持
            var sorted = targetList.OrderByDescending(x => x.ratingValue).Take(maxSlots).ToList();
            if (isNewSong) saveData.newSongsTop15 = sorted;
            else saveData.oldSongsTop35 = sorted;

            // 総合レーティング再計算
            saveData.totalDeluxeRating = saveData.newSongsTop15.Sum(x => x.ratingValue) + saveData.oldSongsTop35.Sum(x => x.ratingValue);
            SaveData();
            return singleRate;
        }

        private void GetRankAndFactor(float ach, out string rank, out float factor)
        {
            if (ach >= 100.5000f) { rank = "SSS+"; factor = 22.4f; }
            else if (ach >= 100.0000f) { rank = "SSS"; factor = 21.6f; }
            else if (ach >= 99.5000f) { rank = "SS+"; factor = 21.1f; }
            else if (ach >= 99.0000f) { rank = "SS"; factor = 20.8f; }
            else if (ach >= 98.0000f) { rank = "S+"; factor = 20.3f; }
            else if (ach >= 97.0000f) { rank = "S"; factor = 20.0f; }
            else if (ach >= 94.0000f) { rank = "AAA"; factor = 16.8f; }
            else if (ach >= 90.0000f) { rank = "AA"; factor = 15.2f; }
            else if (ach >= 80.0000f) { rank = "A"; factor = 13.6f; }
            else { rank = "BBB以下"; factor = 10.0f; }
        }

        public Color GetRatingFrameColor()
        {
            int r = saveData.totalDeluxeRating;
            if (r >= 15000) return new Color(0.95f, 0.35f, 0.85f); // 虹 (15000〜)
            if (r >= 14500) return new Color(0.95f, 0.85f, 0.35f); // プラチナ (14500〜)
            if (r >= 14000) return new Color(1.0f, 0.75f, 0.1f);   // 金 (14000〜)
            if (r >= 13000) return new Color(0.75f, 0.8f, 0.85f);  // 銀 (13000〜)
            if (r >= 12000) return new Color(0.8f, 0.5f, 0.25f);   // 銅 (12000〜)
            if (r >= 10000) return new Color(0.6f, 0.25f, 0.85f);  // 紫 (10000〜)
            if (r >= 7000)  return new Color(0.9f, 0.2f, 0.2f);    // 赤 (7000〜)
            if (r >= 4000)  return new Color(0.95f, 0.85f, 0.1f);  // 黄 (4000〜)
            if (r >= 2000)  return new Color(0.2f, 0.75f, 0.3f);   // 緑 (2000〜)
            if (r >= 1000)  return new Color(0.2f, 0.55f, 0.95f);  // 青 (1000〜)
            return new Color(0.65f, 0.65f, 0.65f);                 // 白 (〜999)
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

        public void OnNoteJudged(string judgeType)
        {
            if (currentMode != CustomGameMode.Course && currentMode != CustomGameMode.Kaleidxscope) return;
            if (isCourseFailed) return;

            int damage = 0;
            switch (judgeType)
            {
                case "PERFECT":
                    if (activeCourse.criticalOnlyDamage) damage = 1;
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
                }
            }
        }

        public bool OnCourseTrackFinished()
