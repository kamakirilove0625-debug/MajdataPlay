using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace MajdataPlay.CustomModes
{
    public class ArcadeModeUIController : MonoBehaviour
    {
        public static ArcadeModeUIController Instance { get; private set; }

        private Canvas overlayCanvas;
        private GameObject modeSelectPanel;
        private GameObject playHudPanel;
        private GameObject dramaticOverlayPanel;

        private Text hudTopText;
        private Text hudSubText;
        private Text dramaticTitleText;
        private Text dramaticSubText;
        private Image dramaticBgImage;

        private Button quickRetryButton;
        private float quickRetryHoldTime = 0f;
        private bool isHoldingRetry = false;

        // 公式準拠の段位・カレイドスコープ定義リスト
        private List<CourseRule> presetCourses = new List<CourseRule>();
        private List<CourseRule> presetKaleidx = new List<CourseRule>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitOfficialPresets();
                BuildOverlayCanvas();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitOfficialPresets()
        {
            // 公式攻略サイト準拠：段位認定データ
            presetCourses.Add(new CourseRule { courseName = "初段 (LIFE 350)", initialLife = 350, greatDamage = 0, goodDamage = 2, missDamage = 5, clearRecovery = 20, failImmediatelyOnZero = false });
            presetCourses.Add(new CourseRule { courseName = "五段 (LIFE 700)", initialLife = 700, greatDamage = 2, goodDamage = 2, missDamage = 5, clearRecovery = 50, failImmediatelyOnZero = false });
            presetCourses.Add(new CourseRule { courseName = "十段 (LIFE 900)", initialLife = 900, greatDamage = 2, goodDamage = 2, missDamage = 5, clearRecovery = 30, failImmediatelyOnZero = false });
            presetCourses.Add(new CourseRule { courseName = "真十段 (LIFE 50 / 即閉店)", initialLife = 50, greatDamage = 2, goodDamage = 3, missDamage = 5, clearRecovery = 10, failImmediatelyOnZero = true });
            presetCourses.Add(new CourseRule { courseName = "真皆伝 (LIFE 50 / 即閉店)", initialLife = 50, greatDamage = 2, goodDamage = 3, missDamage = 5, clearRecovery = 5, failImmediatelyOnZero = true });
            presetCourses.Add(new CourseRule { courseName = "裏皆伝 (LIFE 10 / 回復0)", initialLife = 10, greatDamage = 1, goodDamage = 3, missDamage = 10, clearRecovery = 0, failImmediatelyOnZero = true });

            // 公式攻略サイト準拠：カレイドスコープ門データ
            presetKaleidx.Add(new CourseRule { courseName = "青の扉 (LIFE 100 / 緩和)", initialLife = 100, greatDamage = 1, goodDamage = 1, missDamage = 1, clearRecovery = 0, failImmediatelyOnZero = true });
            presetKaleidx.Add(new CourseRule { courseName = "白の扉 (LIFE 50)", initialLife = 50, greatDamage = 1, goodDamage = 1, missDamage = 1, clearRecovery = 0, failImmediatelyOnZero = true });
            presetKaleidx.Add(new CourseRule { courseName = "黒の扉 (LIFE 10)", initialLife = 10, greatDamage = 1, goodDamage = 1, missDamage = 1, clearRecovery = 0, failImmediatelyOnZero = true });
            presetKaleidx.Add(new CourseRule { courseName = "希望の扉 (LIFE 1 / 初期条件)", initialLife = 1, greatDamage = 1, goodDamage = 1, missDamage = 1, clearRecovery = 0, failImmediatelyOnZero = true });
            presetKaleidx.Add(new CourseRule { courseName = "最終章 Xaleid◆scopiX (後半C-PERFECT限定)", initialLife = 10, greatDamage = 1, goodDamage = 1, missDamage = 1, clearRecovery = 0, failImmediatelyOnZero = true, criticalOnlyDamage = true });
        }

        private void BuildOverlayCanvas()
        {
            GameObject canvasObj = new GameObject("ArcadeModeOverlayCanvas");
            canvasObj.transform.SetParent(transform);
            overlayCanvas = canvasObj.AddComponent<Canvas>();
            overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            overlayCanvas.sortingOrder = 9999;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            canvasObj.AddComponent<GraphicRaycaster>();

            // 画面右上の「MODE SELECT」起動ボタン（常時表示）
            CreateButton(canvasObj.transform, "MODE\nSELECT", new Vector2(930, 860), new Vector2(220, 110), new Color(0.15f, 0.45f, 0.9f, 0.9f), () =>
            {
                modeSelectPanel.SetActive(!modeSelectPanel.activeSelf);
            });

            // プレイ中HUD（上部ステータスバー）
            playHudPanel = CreatePanel(canvasObj.transform, new Vector2(0, 820), new Vector2(720, 160), new Color(0f, 0f, 0f, 0.75f));
            hudTopText = CreateText(playHudPanel.transform, "NORMAL MODE", new Vector2(0, 35), 34, Color.white);
            hudSubText = CreateText(playHudPanel.transform, "", new Vector2(0, -35), 26, Color.yellow);
            playHudPanel.SetActive(false);

            // フリーダム用クイックリトライボタン
            quickRetryButton = CreateButton(canvasObj.transform, "QUICK RETRY\n(長押しで即やり直し)", new Vector2(-360, -820), new Vector2(300, 120), new Color(0.85f, 0.2f, 0.2f, 0.9f), () =>
            {
                TriggerQuickRetry();
            });
            quickRetryButton.gameObject.SetActive(false);

            // モード選択メニューパネル
            BuildModeMenu(canvasObj.transform);

            // 扉開閉・合格不合格・シーズン29昇格のフルスクリーン演出パネル
            dramaticOverlayPanel = CreatePanel(canvasObj.transform, Vector2.zero, new Vector2(1080, 1920), new Color(0f, 0f, 0f, 0.92f));
            dramaticBgImage = dramaticOverlayPanel.GetComponent<Image>();
            dramaticTitleText = CreateText(dramaticOverlayPanel.transform, "", new Vector2(0, 120), 64, Color.yellow);
            dramaticSubText = CreateText(dramaticOverlayPanel.transform, "", new Vector2(0, -60), 36, Color.white);
            dramaticOverlayPanel.SetActive(false);
        }

        private void BuildModeMenu(Transform parent)
        {
            modeSelectPanel = CreatePanel(parent, Vector2.zero, new Vector2(960, 1500), new Color(0.08f, 0.1f, 0.18f, 0.96f));
            CreateText(modeSelectPanel.transform, "◆ 拡張アーケードモード選択 ◆", new Vector2(0, 660), 42, Color.cyan);

            float y = 520f;
            // 1. 通常モード
            CreateButton(modeSelectPanel.transform, "通常モードに戻す", new Vector2(0, y), new Vector2(820, 90), Color.gray, () =>
            {
                ArcadeModeManager.Instance.currentMode = CustomGameMode.Normal;
                modeSelectPanel.SetActive(false);
            });
            y -= 120f;

            // 2. 段位認定（代表コース）
            foreach (var c in presetCourses)
            {
                var rule = c;
                CreateButton(modeSelectPanel.transform, $"【段位認定】{rule.courseName}", new Vector2(0, y), new Vector2(820, 85), new Color(0.75f, 0.45f, 0.1f), () =>
                {
                    ArcadeModeManager.Instance.StartCourseOrKaleidx(rule, false);
                    modeSelectPanel.SetActive(false);
                    ShowDramaticBanner($"段位認定：{rule.courseName}", "4曲連続プレイ開始！LIFEを保って合格を目指せ！", new Color(0.25f, 0.15f, 0.05f, 0.95f), 2.5f);
                });
                y -= 98f;
            }

            // 3. カレイドスコープ
            foreach (var k in presetKaleidx)
            {
                var rule = k;
                CreateButton(modeSelectPanel.transform, $"【KALEIDXSCOPE】{rule.courseName}", new Vector2(0, y), new Vector2(820, 85), new Color(0.35f, 0.15f, 0.65f), () =>
                {
                    ArcadeModeManager.Instance.StartCourseOrKaleidx(rule, true);
                    modeSelectPanel.SetActive(false);
                    ShowDramaticBanner("KALEIDXSCOPE - 扉が開く -", $"{rule.courseName}\n曲間回復なし・LIFE 0で即強制終了", new Color(0.15f, 0.05f, 0.35f, 0.96f), 3.0f);
                });
                y -= 98f;
            }

            // 4. フリーダムモード
            CreateButton(modeSelectPanel.transform, "【FREEDOM MODE】10分フリーダム開始", new Vector2(-210, y), new Vector2(400, 90), new Color(0.1f, 0.6f, 0.4f), () =>
            {
                ArcadeModeManager.Instance.StartFreedomMode(false);
                modeSelectPanel.SetActive(false);
                ShowDramaticBanner("FREEDOM MODE START", "制限時間 10:00 / クイックリトライ有効", new Color(0.05f, 0.25f, 0.2f, 0.95f), 2.2f);
            });
            CreateButton(modeSelectPanel.transform, "【FREEDOM】パス使用(12分)", new Vector2(210, y), new Vector2(400, 90), new Color(0.1f, 0.7f, 0.5f), () =>
            {
                ArcadeModeManager.Instance.StartFreedomMode(true);
                modeSelectPanel.SetActive(false);
                ShowDramaticBanner("FREEDOM PASS ACTIVE", "制限時間 12:00 / クイックリトライ有効", new Color(0.05f, 0.3f, 0.25f, 0.95f), 2.2f);
            });
            y -= 115f;

            // 5. オトモダチ対戦 シーズン29 & ちほー
            CreateButton(modeSelectPanel.transform, "【オトモダチ対戦 S29】マッチング開始", new Vector2(-210, y), new Vector2(400, 95), new Color(0.8f, 0.25f, 0.5f), () =>
            {
                var mgr = ArcadeModeManager.Instance;
                mgr.currentMode = CustomGameMode.Otomodachi;
                mgr.targetRivalAchievement = 100.2500f;
                modeSelectPanel.SetActive(false);
                ShowDramaticBanner($"オトモダチ対戦 SEASON 29", $"現在クラス: {mgr.saveData.currentClass} (CP: {mgr.saveData.currentCP})\n相手目標スコア: {mgr.targetRivalAchievement:F4}% / 現在SP: {mgr.saveData.season29SP}/300", new Color(0.3f, 0.08f, 0.2f, 0.95f), 3.0f);
            });

            CreateButton(modeSelectPanel.transform, "【ちほー進行】走行モードON", new Vector2(210, y), new Vector2(400, 95), new Color(0.2f, 0.55f, 0.85f), () =>
            {
                var mgr = ArcadeModeManager.Instance;
                mgr.currentMode = CustomGameMode.Chiho;
                modeSelectPanel.SetActive(false);
