using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    public class ArcadeSceneHook : MonoBehaviour
    {
        public static ArcadeSceneHook Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                SceneManager.sceneLoaded += OnSceneLoaded;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var mgr = ArcadeModeManager.Instance;
            var ui = ArcadeModeUIController.Instance;
            if (mgr == null || ui == null) return;

            string sceneName = scene.name;

            // 1. プレイ画面（Game）に入った時の公式風イントロ演出
            if (sceneName.Contains("Game") && !sceneName.Contains("Result"))
            {
                if (mgr.currentMode == CustomGameMode.Course)
                {
                    ui.ShowDramaticBanner(
                        $"段位認定 TRACK {mgr.currentTrackIndex + 1} / 4",
                        $"{mgr.activeCourse.courseName}\n現在LIFE: {mgr.currentLife} / {mgr.activeCourse.initialLife}",
                        new Color(0.25f, 0.15f, 0.05f, 0.92f),
                        1.8f
                    );
                }
                else if (mgr.currentMode == CustomGameMode.Kaleidxscope)
                {
                    string phaseInfo = mgr.activeCourse.criticalOnlyDamage
                        ? "【警告】後半フェーズ：CRITICAL PERFECT以外でLIFE減少！"
                        : "曲間回復なし・LIFE 0で即強制終了（扉が閉じます）";
                    ui.ShowDramaticBanner(
                        $"KALEIDXSCOPE - TRACK {mgr.currentTrackIndex + 1} / 3",
                        $"{mgr.activeCourse.courseName}\n{phaseInfo}",
                        new Color(0.15f, 0.05f, 0.35f, 0.94f),
                        2.0f
                    );
                }
            }

            // 2. リザルト画面（Result）に入った時の自動計算＆公式演出
            if (sceneName.Contains("Result") && !sceneName.Contains("Total"))
            {
                StartCoroutine(HandleResultAutoRoutine());
            }
        }

        private IEnumerator HandleResultAutoRoutine()
        {
            // リザルト画面の数値描画が完了するまで少し待機
            yield return new WaitForSecondsRealtime(0.9f);

            var mgr = ArcadeModeManager.Instance;
            var ui = ArcadeModeUIController.Instance;
            if (mgr == null || ui == null) yield break;

            // 画面上のテキストから達成率(%)を自動読み取り（読み取れない場合は100.5000%を基準値とする）
            float detectedAchievement = DetectAchievementFromScreen();
            string detectedTitle = DetectSongTitleFromScreen();

            // 【全モード共通】でらっくすレーティング自動計算・枠更新
            int prevRating = mgr.saveData.totalDeluxeRating;
            int singleRate = mgr.RecordSongRating(detectedTitle, 13.5f, detectedAchievement, true);
            int ratingDiff = mgr.saveData.totalDeluxeRating - prevRating;
            string ratingNotice = ratingDiff > 0
                ? $"\n★ でらっくすレーティング UP! {prevRating} → {mgr.saveData.totalDeluxeRating} (+{ratingDiff}) ★"
                : $"\n単曲レート: {singleRate} (総合レート: {mgr.saveData.totalDeluxeRating})";

            // モード別の公式演出処理
            if (mgr.currentMode == CustomGameMode.Course || mgr.currentMode == CustomGameMode.Kaleidxscope)
            {
                bool hasNext = mgr.OnCourseTrackFinished();
                if (mgr.isCourseFailed || mgr.currentLife <= 0)
                {
                    ui.ShowDramaticBanner(
                        mgr.currentMode == CustomGameMode.Kaleidxscope ? "FAILED - 扉が閉じた -" : "段位認定 不合格...",
                        $"LIFEが0になりました。{ratingNotice}",
                        new Color(0.42f, 0.05f, 0.05f, 0.95f),
                        3.5f
                    );
                    mgr.currentMode = CustomGameMode.Normal;
                }
                else if (hasNext)
                {
                    string recText = mgr.currentMode == CustomGameMode.Course
                        ? $"クリア回復 +{mgr.activeCourse.clearRecovery} → 残りLIFE: {mgr.currentLife}"
                        : $"回復なし → 残りLIFE: {mgr.currentLife}";
                    ui.ShowDramaticBanner(
                        "TRACK CLEAR! 次の課題曲へ",
                        $"{recText}{ratingNotice}",
                        new Color(0.1f, 0.3f, 0.15f, 0.95f),
                        2.6f
                    );
                }
                else
                {
                    mgr.saveData.tickets15x++;
                    mgr.SaveData();
                    ui.ShowDramaticBanner(
                        mgr.currentMode == CustomGameMode.Kaleidxscope ? "★ KALEIDXSCOPE 制覇！ ★" : $"★ {mgr.activeCourse.courseName} 合格！ ★",
                        $"最終残LIFE: {mgr.currentLife} / 1.5倍チケット獲得！{ratingNotice}",
                        new Color(0.5f, 0.35f, 0.05f, 0.96f),
                        4.0f
                    );
                    mgr.currentMode = CustomGameMode.Normal;
                }
            }
            else if (mgr.currentMode == CustomGameMode.Otomodachi)
            {
                int prevSP = mgr.saveData.season29SP;
                mgr.ProcessOtomodachiResult(detectedAchievement);
                string rewardMsg = (prevSP < 300 && mgr.saveData.season29SP >= 300)
                    ? "\n★ 300SP到達！『居並ぶ穀物と溜息まじりの運送屋』解禁！ ★"
                    : "";
                ui.ShowDramaticBanner(
                    "オトモダチ対戦 SEASON 29 結果",
                    $"達成率: {detectedAchievement:F4}% vs 相手: {mgr.targetRivalAchievement:F4}%\nClass: {mgr.saveData.currentClass} (CP: {mgr.saveData.currentCP}) | SP: {mgr.saveData.season29SP}/300{rewardMsg}{ratingNotice}",
                    new Color(0.35f, 0.1f, 0.25f, 0.95f),
                    3.8f
                );
            }
            else if (mgr.currentMode == CustomGameMode.Chiho)
            {
                bool isFC = detectedAchievement >= 99.0f;
                bool isAP = detectedAchievement >= 100.5f;
                float gained = mgr.AddChihoDistance(isFC, isAP, true, mgr.saveData.tickets15x > 0);
                ui.ShowDramaticBanner(
                    $"ちほー進行 +{gained:F1} km！",
                    $"{mgr.saveData.currentChihoName} 累計: {mgr.saveData.chihoDistanceKm:F1} km{ratingNotice}",
                    new Color(0.08f, 0.25f, 0.45f, 0.95f),
                    3.2f
                );
            }
            else if (ratingDiff > 0)
            {
                // 通常モードでもレートが上がった場合はお祝いバナーを表示
                ui.ShowDramaticBanner(
                    "でらっくすレーティング UP！",
                    $"{detectedTitle} ({detectedAchievement:F4}%)\n{prevRating} → {mgr.saveData.totalDeluxeRating} (+{ratingDiff})",
                    new Color(0.15f, 0.2f, 0.45f, 0.92f),
                    2.8f
                );
            }
        }

        private float DetectAchievementFromScreen()
        {
            Text[] allTexts = FindObjectsOfType<Text>();
            foreach (var t in allTexts)
            {
                if (t != null && !string.IsNullOrEmpty(t.text) && t.text.Contains("%"))
                {
                    string cleaned = t.text.Replace("%", "").Trim();
                    if (float.TryParse(cleaned, out float val) && val >= 0f && val <= 101.0000f)
                    {
                        return val;
                    }
                }
            }
            return 100.5000f;
        }

        private string DetectSongTitleFromScreen()
        {
            Text[] allTexts = FindObjectsOfType<Text>();
            foreach (var t in allTexts)
            {
                if (t != null && !string.IsNullOrEmpty(t.text) && t.text.Length >= 2 && t.text.Length <= 40)
                {
                    if (!t.text.Contains("%") && !t.text.Contains("RATING") && !t.text.Contains("MODE"))
                    {
                        return t.text.Trim();
                    }
                }
            }
            return "Played Track";
        }
    }
}
