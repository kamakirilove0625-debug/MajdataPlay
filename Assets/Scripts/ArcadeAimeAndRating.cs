using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    public class ArcadeAimeAndRating : MonoBehaviour
    {
        public static ArcadeAimeAndRating Instance { get; private set; }

        private Text nameText;
        private Text ratingText;
        private Image ratingBg;
        private Image rankBorderFrame;
        private GameObject aimeModal;
        private InputField nameInput;
        private InputField codeInput;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeAimeAndRating");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeAimeAndRating>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene sc, LoadSceneMode mode)
        {
            if (sc.name.Contains("List") || sc.name.Contains("Select"))
            {
                rankBorderFrame.gameObject.SetActive(false);
            }
            if (sc.name.Contains("Result") && !sc.name.Contains("Total"))
            {
                StartCoroutine(ProcessResultRating());
            }
        }

        private IEnumerator ProcessResultRating()
        {
            yield return new WaitForSecondsRealtime(0.9f);
            var core = ArcadeCore.Instance;
            if (core == null) yield break;

            float ach = 100.5000f;
            foreach (var t in FindObjectsOfType<Text>())
            {
                if (t != null && t.text.Contains("%") && float.TryParse(t.text.Replace("%", "").Trim(), out float v))
                {
                    ach = v;
                    break;
                }
            }

            // 1. 達成率S (97.0000%) 未満は枠の色を変化させない
            if (ach >= 97.0000f)
            {
                Color c = GetRankColor(ach);
                rankBorderFrame.color = new Color(c.r, c.g, c.b, 0.25f);
                rankBorderFrame.gameObject.SetActive(true);
            }
            else
            {
                rankBorderFrame.gameObject.SetActive(false);
            }

            // 2. 公式計算式で単曲レート加算 (定数13.5想定)
            float factor = ach >= 100.5f ? 22.4f : (ach >= 100.0f ? 21.6f : (ach >= 99.5f ? 21.1f : (ach >= 99.0f ? 20.8f : (ach >= 98.0f ? 20.3f : (ach >= 97.0f ? 20.0f : 16.8f)))));
            int addRate = Mathf.FloorToInt(13.5f * (Mathf.Min(100.5f, ach) / 100f) * factor);
            core.save.deluxeRating += addRate;
            core.save.totalPlayCount++;
            core.Save();
        }

        private Color GetRankColor(float ach)
        {
            if (ach >= 100.5000f) return new Color(1.0f, 0.45f, 0.9f);  // SSS+
            if (ach >= 100.0000f) return new Color(0.45f, 0.85f, 1.0f); // SSS
            if (ach >= 99.0000f)  return new Color(1.0f, 0.8f, 0.15f);  // SS / SS+
            return new Color(0.75f, 0.8f, 0.85f);                       // S / S+
        }

        private Color GetRatingFrameColor(int r)
        {
            if (r >= 15000) return new Color(0.95f, 0.35f, 0.85f); // 虹
            if (r >= 14500) return new Color(0.95f, 0.85f, 0.35f); // プラチナ
            if (r >= 14000) return new Color(1.0f, 0.75f, 0.1f);   // 金
            if (r >= 13000) return new Color(0.75f, 0.8f, 0.85f);  // 銀
            if (r >= 12000) return new Color(0.8f, 0.5f, 0.25f);   // 銅
            if (r >= 10000) return new Color(0.6f, 0.25f, 0.85f);  // 紫 (宴会場・オトモダチ開放)
            if (r >= 7000)  return new Color(0.9f, 0.2f, 0.2f);    // 赤
            if (r >= 4000)  return new Color(0.95f, 0.85f, 0.1f);  // 黄
            if (r >= 2000)  return new Color(0.2f, 0.75f, 0.3f);   // 緑
            if (r >= 1000)  return new Color(0.2f, 0.55f, 0.95f);  // 青
            return Color.gray;                                     // 白
        }

        private void Update()
        {
            var core = ArcadeCore.Instance;
            if (core == null || nameText == null) return;

            nameText.text = core.save.isAimeRegistered ? core.save.playerName : "GUEST (タップでAime登録)";
            ratingText.text = $"RATING: {core.save.deluxeRating}";
            ratingBg.color = GetRatingFrameColor(core.save.deluxeRating);
        }

        private void BuildUI()
        {
            var cGo = new GameObject("AimeRatingCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10001;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            var borderGo = MakePanel(cGo.transform, Vector2.zero, new Vector2(1060, 1900), Color.clear);
            rankBorderFrame = borderGo.GetComponent<Image>();
            rankBorderFrame.raycastTarget = false;
            rankBorderFrame.gameObject.SetActive(false);

            var bar = MakePanel(cGo.transform, new Vector2(-130, 895), new Vector2(780, 96), new Color(0.05f, 0.08f, 0.16f, 0.9f));
            nameText = MakeText(bar.transform, "GUEST", new Vector2(-180, 0), 26, Color.white);

            var rBox = MakePanel(bar.transform, new Vector2(200, 0), new Vector2(330, 70), Color.gray);
            ratingBg = rBox.GetComponent<Image>();
            ratingText = MakeText(rBox.transform, "RATING: 0", Vector2.zero, 28, Color.white);

            bar.AddComponent<Button>().onClick.AddListener(() => aimeModal.SetActive(!aimeModal.activeSelf));

            // Aime登録モーダル
            aimeModal = MakePanel(cGo.transform, Vector2.zero, new Vector2(900, 960), new Color(0.06f, 0.12f, 0.24f, 0.98f));
            MakeText(aimeModal.transform, "◆ 疑似Aimeカード登録 ◆", new Vector2(0, 380), 38, Color.cyan);
            nameInput = MakeInput(aimeModal.transform, "プレイヤー名", new Vector2(0, 210), new Vector2(700, 80));
            codeInput = MakeInput(aimeModal.transform, "20桁アクセスコード", new Vector2(0, 80), new Vector2(700, 80));

            var autoBtn = MakePanel(aimeModal.transform, new Vector2(0, -40), new Vector2(700, 75), new Color(0.2f, 0.5f, 0.8f));
            autoBtn.AddComponent<Button>().onClick.AddListener(() =>
            {
                string s = "";
                for (int i = 0; i < 20; i++) s += Random.Range(0, 10).ToString();
                codeInput.text = s;
            });
            MakeText(autoBtn.transform, "20桁Aimeコードを自動発行", Vector2.zero, 24, Color.white);

            var okBtn = MakePanel(aimeModal.transform, new Vector2(0, -170), new Vector2(700, 95), new Color(0.1f, 0.75f, 0.35f));
            okBtn.AddComponent<Button>().onClick.AddListener(() =>
            {
                var core = ArcadeCore.Instance;
                if (core != null)
                {
                    core.save.isAimeRegistered = true;
                    core.save.playerName = string.IsNullOrEmpty(nameInput.text) ? "ｍａｉｍａｉ" : nameInput.text;
                    core.save.aimeCode = string.IsNullOrEmpty(codeInput.text) ? "30001234567890123456" : codeInput.text;
                    core.Save();
                }
                aimeModal.SetActive(false);
            });
            MakeText(okBtn.transform, "カードをタッチして登録完了！", Vector2.zero, 28, Color.white);

            var closeBtn = MakePanel(aimeModal.transform, new Vector2(0, -320), new Vector2(360, 75), Color.gray);
            closeBtn.AddComponent<Button>().onClick.AddListener(() => aimeModal.SetActive(false));
            MakeText(closeBtn.transform, "閉じる", Vector2.zero, 26, Color.white);

            aimeModal.SetActive(false);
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
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(860, 120);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }

        private InputField MakeInput(Transform p, string ph, Vector2 pos, Vector2 size)
        {
            var g = MakePanel(p, pos, size, Color.white);
            var inp = g.AddComponent<InputField>();
            inp.textComponent = MakeText(g.transform, "", Vector2.zero, 26, Color.black);
            inp.placeholder = MakeText(g.transform, ph, Vector2.zero, 24, Color.gray);
            return inp;
        }
    }
}
