using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    public class ArcadeFreedomMode : MonoBehaviour
    {
        public static ArcadeFreedomMode Instance { get; private set; }

        public float remainingSeconds = 600f;
        private GameObject timerBar;
        private Text timerText;
        private GameObject retryBtnGo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeFreedomMode");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeFreedomMode>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUI();
        }

        public void StartFreedom(bool usePass)
        {
            var core = ArcadeCore.Instance;
            if (core == null) return;
            core.currentMode = ArcadeModeType.Freedom;
            remainingSeconds = usePass ? 720f : 600f;
        }

        private void Update()
        {
            var core = ArcadeCore.Instance;
            bool isFreedom = core != null && core.currentMode == ArcadeModeType.Freedom;

            if (timerBar != null) timerBar.SetActive(isFreedom);
            if (!isFreedom)
            {
                if (retryBtnGo != null) retryBtnGo.SetActive(false);
                return;
            }

            if (remainingSeconds > 0f)
            {
                remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.deltaTime);
            }

            int m = Mathf.FloorToInt(remainingSeconds / 60f);
            int s = Mathf.FloorToInt(remainingSeconds % 60f);
            timerText.text = remainingSeconds > 0f
                ? $"[FREEDOM 1人専用] 残り {m:00}:{s:00}"
                : "[FREEDOM] TIME UP! この曲終了までプレイ可";

            string sc = SceneManager.GetActiveScene().name;
            bool isPlaying = sc.Contains("Game") && !sc.Contains("Result");
            if (retryBtnGo != null) retryBtnGo.SetActive(isPlaying && remainingSeconds > 0f);
        }

        private void BuildUI()
        {
            var cGo = new GameObject("FreedomCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10002;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            // フリーダムモード起動ボタン（上部右寄り）
            var startBtn = MakePanel(cGo.transform, new Vector2(360, 815), new Vector2(310, 62), new Color(0.1f, 0.65f, 0.45f, 0.94f));
            startBtn.AddComponent<Button>().onClick.AddListener(() => StartFreedom(false));
            MakeText(startBtn.transform, "FREEDOM(10分)開始", Vector2.zero, 21, Color.white);

            // 残り時間バー
            timerBar = MakePanel(cGo.transform, new Vector2(-180, 815), new Vector2(680, 62), new Color(0.05f, 0.25f, 0.2f, 0.94f));
            timerText = MakeText(timerBar.transform, "", Vector2.zero, 24, Color.yellow);
            timerBar.SetActive(false);

            // クイックリトライボタン（プレイ中左下）
            retryBtnGo = MakePanel(cGo.transform, new Vector2(-360, -840), new Vector2(300, 100), new Color(0.85f, 0.2f, 0.2f, 0.94f));
            retryBtnGo.AddComponent<Button>().onClick.AddListener(() =>
            {
                if (remainingSeconds > 0f)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
            });
            MakeText(retryBtnGo.transform, "QUICK RETRY\n(即やり直し)", Vector2.zero, 24, Color.white);
            retryBtnGo.SetActive(false);
        }

        private GameObject MakePanel(Transform p, Vector2 pos, Vector2 size, Color col)
        {
            var g = new GameObject("P"); g.transform.SetParent(p, false);
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = size;
            g.AddComponent<Image>().color = col; return g;
        }

        private Text MakeText(Transform p, string t, Vector2 pos, int sz, Color col)
        {
            var g = new GameObject("T"); g.transform.SetParent(p, false);
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(660, 80);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }
    }
}
