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
        private GameObject aimeLoginPanel;
        private GameObject ratingDetailPanel;
        private GameObject playHudPanel;
        private GameObject dramaticOverlayPanel;

        // Aimeカード・レーティング表示バー（常時右上表示）
        private Text headerPlayerNameText;
        private Text headerRatingText;
        private Image headerRatingFrameImage;

        // プレイ中HUD
        private Text hudTopText;
        private Text hudSubText;

        // フルスクリーン演出
        private Text dramaticTitleText;
        private Text dramaticSubText;
        private Image dramaticBgImage;

        // フリーダム用クイックリトライ
        private Button quickRetryButton;

        // Aime登録入力欄
        private InputField aimeCodeInput;
        private InputField playerNameInput;

        // レーティング詳細テキスト
        private Text ratingBreakdownText;

        // 公式攻略サイト準拠：段位・カレイドスコープ定義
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

            // 1. 画面上部のプレイヤーカード（疑似Aime＆でらっくすレーティング常時表示）
            GameObject profileBar = CreatePanel(canvasObj.transform, new Vector2(-130, 895), new Vector2(780, 100), new Color(0.05f, 0.08f, 0.15f, 0.88f));
            headerPlayerNameText = CreateText(profileBar.transform, "GUEST (未ログイン)", new Vector2(-180, 0), 28, Color.white);

            GameObject ratingBadge = CreatePanel(profileBar.transform, new Vector2(200, 0), new Vector2(340, 74), Color.gray);
            headerRatingFrameImage = ratingBadge.GetComponent<Image>();
            headerRatingText = CreateText(ratingBadge.transform, "RATING: 0", Vector2.zero, 30, Color.white);

            // プロフィールバーをタップするとAime登録・レーティング詳細を開く
            Button profileBtn = profileBar.AddComponent<Button>();
            profileBtn.onClick.AddListener(() =>
            {
                var mgr = ArcadeModeManager.Instance;
                if (mgr != null && !mgr.saveData.isAimeRegistered)
                {
                    aimeLoginPanel.SetActive(true);
                }
                else
                {
                    RefreshRatingBreakdown();
                    ratingDetailPanel.SetActive(!ratingDetailPanel.activeSelf);
                }
            });

            // 2. 画面右上の「MODE SELECT」起動ボタン
            CreateButton(canvasObj.transform, "MODE\nSELECT", new Vector2(410, 895), new Vector2(210, 100), new Color(0.15f, 0.45f, 0.9f, 0.92f), () =>
            {
                modeSelectPanel.SetActive(!modeSelectPanel.activeSelf);
            });

            // 3. プレイ中HUD（上部ステータスバー）
            playHudPanel = CreatePanel(canvasObj.transform, new Vector2(0, 775), new Vector2(980, 115), new Color(0f, 0f, 0f, 0.78f));
            hudTopText = CreateText(playHudPanel.transform, "NORMAL MODE", new Vector2(0, 26), 30, Color.white);
            hudSubText = CreateText(playHudPanel.transform, "", new Vector2(0, -26), 24, Color.yellow);
            playHudPanel.SetActive(false);

            // 4. フリーダム用クイックリトライボタン
            quickRetryButton = CreateButton(canvasObj.transform, "QUICK RETRY\n(即やり直し)", new Vector2(-360, -840), new Vector2(300, 110), new Color(0.85f, 0.2f, 0.2f, 0.92f), () =>
            {
                TriggerQuickRetry();
            });
            quickRetryButton.gameObject.SetActive(false);

            // 5. 各種モーダルウィンドウ生成
            BuildModeMenu(canvasObj.transform);
            BuildAimeLoginPanel(canvasObj.transform);
            BuildRatingDetailPanel(canvasObj.transform);

            // 6. フルスクリーン演出パネル（Aimeタッチ・扉開閉・合格不合格・昇格）
            dramaticOverlayPanel = CreatePanel(canvasObj.transform, Vector2.zero, new Vector2(1080, 1920), new Color(0f, 0f, 0f, 0.94f));
            dramaticBgImage = dramaticOverlayPanel.GetComponent<Image>();
            dramaticTitleText = CreateText(dramaticOverlayPanel.transform, "", new Vector2(0, 140), 58, Color.yellow);
            dramaticSubText = CreateText(dramaticOverlayPanel.transform, "", new Vector2(0, -60), 34, Color.white);
            dramaticOverlayPanel.SetActive(false);
        }

        // ==========================================
        // 疑似Aimeカードタッチ＆新規登録パネル
        // ==========================================
        private void BuildAimeLoginPanel(Transform parent)
        {
            aimeLoginPanel = CreatePanel(parent, Vector2.zero, new Vector2(920, 1100), new Color(0.06f, 0.12f, 0.24f, 0.98f));
            CreateText(aimeLoginPanel.transform, "◆ Aime / バナパスポート リーダー ◆", new Vector2(0, 440), 40, Color.cyan);
            CreateText(aimeLoginPanel.transform, "20桁のアクセスコードを入力するか、\n自動発行ボタンで新規Aimeカードを登録してください。", new Vector2(0, 310), 28, Color.white);

            // プレイヤー名入力
            CreateText(aimeLoginPanel.transform, "プレイヤー名（全角8文字まで）", new Vector2(0, 180), 26, Color.yellow);
            playerNameInput = CreateInputField(aimeLoginPanel.transform, "ｍａｉｍａｉ", new Vector2(0, 110), new Vector2(720, 80));

            // 20桁アクセスコード入力
            CreateText(aimeLoginPanel.transform, "Aimeアクセスコード（20桁数字）", new Vector2(0, 0), 26, Color.yellow);
            aimeCodeInput = CreateInputField(aimeLoginPanel.transform, "00000000000000000000", new Vector2(0, -70), new Vector2(720, 80));

            // 20桁ランダム自動発行ボタン
            CreateButton(aimeLoginPanel.transform, "新規Aimeアクセスコードを自動発行", new Vector2(0, -185), new Vector2(720, 80), new Color(0.2f, 0.5f, 0.8f), () =>
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < 20; i++) sb.Append(Random.Range(0, 10));
                aimeCodeInput.text = sb.ToString();
            });

            // タッチしてログイン（登録完了）ボタン
            CreateButton(aimeLoginPanel.transform, "カードをタッチして登録・ログイン！", new Vector2(0, -310), new Vector2(760, 105), new Color(0.1f, 0.75f, 0.35f), () =>
            {
                var mgr = ArcadeModeManager.Instance;
                if (mgr != null)
                {
                    string pName = string.IsNullOrEmpty(playerNameInput.text) ? "ｍａｉｍａｉ" : playerNameInput.text;
                    string code = string.IsNullOrEmpty(aimeCodeInput.text) ? "30001234567890123456" : aimeCodeInput.text;
                    mgr.RegisterAime(code, pName);
