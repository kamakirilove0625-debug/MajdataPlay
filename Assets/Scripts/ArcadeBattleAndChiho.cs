using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    [Serializable]
    public class ChihoStageInfo
    {
        public string era;
        public string name;
        public float goalKm;
        public float pcTriggerKm;
        public string pcBossSong;
        public int pcLife;
    }

    public class ArcadeBattleAndChiho : MonoBehaviour
    {
        public static ArcadeBattleAndChiho Instance { get; private set; }

        public List<ChihoStageInfo> chihos = new List<ChihoStageInfo>();
        public float rivalTargetAch = 100.2500f;

        private GameObject modeModal;
        private GameObject bannerPanel;
        private Text bannerText;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeBattleAndChiho");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeBattleAndChiho>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitChihos();
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void InitChihos()
        {
            chihos.Add(new ChihoStageInfo { era = "でらっくす", name = "でらっくすちほー", goalKm = 500f, pcTriggerKm = 300f, pcBossSong = "でらっくすボス曲", pcLife = 50 });
            chihos.Add(new ChihoStageInfo { era = "SPLASH", name = "スカイストリートちほー", goalKm = 600f, pcTriggerKm = 600f, pcBossSong = "スカイストリート完走曲", pcLife = 30 });
            chihos.Add(new ChihoStageInfo { era = "UNiVERSE", name = "メトロポリスちほー", goalKm = 750f, pcTriggerKm = 750f, pcBossSong = "メトロポリス完走曲", pcLife = 10 });
            chihos.Add(new ChihoStageInfo { era = "FESTiVAL", name = "天界ちほー", goalKm = 800f, pcTriggerKm = 800f, pcBossSong = "天界ボス曲", pcLife = 10 });
            chihos.Add(new ChihoStageInfo { era = "BUDDiES", name = "ブラックローズちほー", goalKm = 900f, pcTriggerKm = 900f, pcBossSong = "ブラックローズ完走曲", pcLife = 1 });
            chihos.Add(new ChihoStageInfo { era = "PRiSM", name = "ドラゴンちほー", goalKm = 1000f, pcTriggerKm = 1000f, pcBossSong = "ドラゴン最終曲", pcLife = 1 });
            chihos.Add(new ChihoStageInfo { era = "CiRCLE/MAGiCAL", name = "マジカルちほー", goalKm = 1200f, pcTriggerKm = 1200f, pcBossSong = "マジカル最終ボス曲", pcLife = 1 });
        }

        private void OnSceneLoaded(Scene sc, LoadSceneMode mode)
        {
            if (sc.name.Contains("Result") && !sc.name.Contains("Total"))
            {
                StartCoroutine(HandleBattleOrChihoResult());
            }
        }
        private IEnumerator HandleBattleOrChihoResult()
        {
            yield return new WaitForSecondsRealtime(1.1f);
            var core = ArcadeCore.Instance;
            if (core == null) yield break;

            float ach = 100.3500f;
            foreach (var t in FindObjectsOfType<Text>())
            {
                if (t != null && t.text.Contains("%") && float.TryParse(t.text.Replace("%", "").Trim(), out float v)) { ach = v; break; }
            }

            if (core.currentMode == ArcadeModeType.Otomodachi)
            {
                bool win = ach >= rivalTargetAch;
                int prevSP = core.save.season29SP;
                core.save.currentCP = Mathf.Max(0, core.save.currentCP + (win ? 4 : -1));
                core.save.season29SP += win ? 20 : 10;
                core.Save();

                string reward = (prevSP < 300 && core.save.season29SP >= 300)
                    ? "\n★ 300SP到達！『居並ぶ穀物と溜息まじりの運送屋』解禁！ ★"
                    : "";
                ShowBanner($"オトモダチ対戦 SEASON 29 {(win ? "WIN!" : "LOSE...")}\nClass: {core.save.currentClass} (CP: {core.save.currentCP}) | SP: {core.save.season29SP}/300{reward}");
            }
            else if (core.currentMode == ArcadeModeType.Chiho)
            {
                float prevDist = core.save.chihoDistanceKm;
                float gained = 12f + (ach >= 99.0f ? 2f : 0f) + 2f; // 基礎12km + FCボーナス + 楽曲ボーナス
                core.save.chihoDistanceKm += gained;
                core.Save();

                var st = chihos.Find(x => x.name == core.save.selectedChiho);
                if (st != null && prevDist < st.pcTriggerKm && core.save.chihoDistanceKm >= st.pcTriggerKm)
                {
                    ShowBanner($"★ パーフェクトチャレンジ発生！ ★\n{st.pcBossSong} (初期LIFE: {st.pcLife})\n累計距離: {core.save.chihoDistanceKm:F1} km");
                }
                else
                {
                    ShowBanner($"ちほー進行 +{gained:F1} km！\n[{core.save.selectedChiho}] 累計: {core.save.chihoDistanceKm:F1} km");
                }
            }
        }

        private void ShowBanner(string msg)
        {
            StopAllCoroutines();
            StartCoroutine(BannerRoutine(msg));
        }

        private IEnumerator BannerRoutine(string msg)
        {
            bannerText.text = msg;
            bannerPanel.SetActive(true);
            yield return new WaitForSecondsRealtime(3.2f);
            bannerPanel.SetActive(false);
        }

        private void BuildUI()
        {
            var cGo = new GameObject("BattleChihoCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10005;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            var openBtn = MakePanel(cGo.transform, new Vector2(360, 605), new Vector2(310, 62), new Color(0.85f, 0.25f, 0.5f, 0.94f));
            openBtn.AddComponent<Button>().onClick.AddListener(() => modeModal.SetActive(!modeModal.activeSelf));
            MakeText(openBtn.transform, "オトモダチ対戦 / ちほー", Vector2.zero, 20, Color.white);

            modeModal = MakePanel(cGo.transform, Vector2.zero, new Vector2(960, 1520), new Color(0.08f, 0.08f, 0.16f, 0.98f));
            MakeText(modeModal.transform, "◆ オトモダチ対戦 S29 ＆ 歴代ちほー ◆", new Vector2(0, 690), 34, Color.yellow);

            // オトモダチ対戦ボタン（レート10000以上開放）
            var battleBtn = MakePanel(modeModal.transform, new Vector2(0, 560), new Vector2(880, 110), new Color(0.82f, 0.2f, 0.48f));
            battleBtn.AddComponent<Button>().onClick.AddListener(() =>
            {
                var core = ArcadeCore.Instance;
                if (core != null && core.save.deluxeRating < 10000)
                {
                    ShowBanner($"未開放 (レーティング10000必要)\n現在レート: {core.save.deluxeRating}");
                    return;
                }
                if (core != null) core.currentMode = ArcadeModeType.Otomodachi;
                modeModal.SetActive(false);
                ShowBanner($"オトモダチ対戦 SEASON 29 開始！\n相手ターゲット: {rivalTargetAch:F4}% / SP: {core.save.season29SP}/300");
            });
            MakeText(battleBtn.transform, "【オトモダチ対戦 シーズン29】開始 (レート10000以上開放)", Vector2.zero, 24, Color.white);

            // 歴代ちほー一覧
            float y = 415f;
            foreach (var ch in chihos)
            {
                var item = ch;
                var row = MakePanel(modeModal.transform, new Vector2(0, y), new Vector2(880, 100), new Color(0.15f, 0.48f, 0.78f));
                row.AddComponent<Button>().onClick.AddListener(() =>
                {
                    var core = ArcadeCore.Instance;
                    if (core != null)
                    {
                        core.currentMode = ArcadeModeType.Chiho;
                        core.save.selectedChiho = item.name;
                        core.Save();
                    }
                    modeModal.SetActive(false);
                    ShowBanner($"ちほーセット：[{item.era}] {item.name}\n目標: {item.goalKm}km / パフェチャレ発生: {item.pcTriggerKm}km");
                });
                MakeText(row.transform, $"[{item.era}] {item.name} (目標 {item.goalKm}km / パフェチャレ {item.pcTriggerKm}km)", Vector2.zero, 22, Color.white);
                y -= 115f;
            }

            var closeBtn = MakePanel(modeModal.transform, new Vector2(0, -660), new Vector2(360, 75), Color.gray);
            closeBtn.AddComponent<Button>().onClick.AddListener(() => modeModal.SetActive(false));
            MakeText(closeBtn.transform, "閉じる", Vector2.zero, 26, Color.white);
            modeModal.SetActive(false);

            bannerPanel = MakePanel(cGo.transform, Vector2.zero, new Vector2(960, 400), new Color(0.15f, 0.12f, 0.3f, 0.96f));
            bannerText = MakeText(bannerPanel.transform, "", Vector2.zero, 30, Color.yellow);
            bannerPanel.SetActive(false);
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
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(900, 340);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }
    }
}
