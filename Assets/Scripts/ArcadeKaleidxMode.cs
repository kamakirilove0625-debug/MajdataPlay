using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    [Serializable]
    public class KaleidxDoorInfo
    {
        public string id;
        public string title;
        public string unlockHint;
        public string bossSong;
        public Vector2 pos;
        public Vector2 size;
        public Color color;
    }

    public class ArcadeKaleidxMode : MonoBehaviour
    {
        public static ArcadeKaleidxMode Instance { get; private set; }

        public List<KaleidxDoorInfo> doors = new List<KaleidxDoorInfo>();
        public List<string> clearedIds = new List<string>();
        public KaleidxDoorInfo activeDoor;
        public int trackIndex = 1; // 1〜3曲目
        public int currentLife = 1;
        public bool isSecondHalf = false;
        public float phaseTimer = 160f;

        private GameObject hudBar;
        private Text hudText;
        private GameObject archModal;
        private Transform archRoot;
        private GameObject eventOverlay;
        private Image eventBg;
        private Text eventText;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeKaleidxMode");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeKaleidxMode>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitDoors();
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void InitDoors()
        {
            doors.Add(new KaleidxDoorInfo { id = "BLUE", title = "青の扉\n(青春エリア)", unlockHint = "条件: 初期開放済", bossSong = "果ての空、僕らが見た光。", pos = new Vector2(-335, 560), size = new Vector2(300, 260), color = new Color(0.12f, 0.45f, 0.92f) });
            doors.Add(new KaleidxDoorInfo { id = "WHITE", title = "白の扉\n(神様エリア)", unlockHint = "条件: プレイ2回以上", bossSong = "氷滅の135小節", pos = new Vector2(335, 560), size = new Vector2(300, 260), color = new Color(0.75f, 0.8f, 0.88f) });
            doors.Add(new KaleidxDoorInfo { id = "PURPLE", title = "紫の扉\n(黒薔薇エリア)", unlockHint = "条件: プレイ4回以上", bossSong = "有明/Ariake", pos = new Vector2(-345, 240), size = new Vector2(300, 260), color = new Color(0.55f, 0.2f, 0.82f) });
            doors.Add(new KaleidxDoorInfo { id = "BLACK", title = "黒の扉\n(終末エリア)", unlockHint = "条件: プレイ6回以上", bossSong = "宙天", pos = new Vector2(345, 240), size = new Vector2(300, 260), color = new Color(0.2f, 0.2f, 0.26f) });
            doors.Add(new KaleidxDoorInfo { id = "YELLOW", title = "黄の扉\n(なないろエリア)", unlockHint = "条件: プレイ8回以上", bossSong = "Åntinomiε", pos = new Vector2(-335, -80), size = new Vector2(300, 260), color = new Color(0.88f, 0.68f, 0.12f) });
            doors.Add(new KaleidxDoorInfo { id = "RED", title = "赤の扉\n(世界樹エリア)", unlockHint = "条件: レート10000以上", bossSong = "FLΛME/FRΦST", pos = new Vector2(335, -80), size = new Vector2(300, 260), color = new Color(0.85f, 0.18f, 0.22f) });
            doors.Add(new KaleidxDoorInfo { id = "PRISM", title = "★プリズムタワー★\n[マスターキー]", unlockHint = "条件: 上記6扉すべて制覇", bossSong = "World's end BLACKBOX", pos = new Vector2(0, 405), size = new Vector2(320, 290), color = new Color(0.35f, 0.72f, 0.88f) });
            doors.Add(new KaleidxDoorInfo { id = "K1", title = "KALEIDXSCOPE\n(1回目・異常領域)", unlockHint = "条件: プリズムタワー制覇", bossSong = "ERROR: 110112050904241903151605", pos = new Vector2(0, 85), size = new Vector2(320, 255), color = new Color(0.45f, 0.08f, 0.15f) });
            doors.Add(new KaleidxDoorInfo { id = "HOPE", title = "✦ 希望の扉 ✦\n[AFTER PANDORA]", unlockHint = "条件: KALEIDXSCOPE(1回目)完走", bossSong = "AFTER PANDORA", pos = new Vector2(-245, -420), size = new Vector2(450, 290), color = new Color(0.82f, 0.62f, 0.15f) });
            doors.Add(new KaleidxDoorInfo { id = "K2", title = "✦ Xaleid◆scopiX ✦\n[最終章・2段階決戦]", unlockHint = "条件: 希望の扉制覇(希望の鍵)", bossSong = "Xaleid◆scopiX (Re:MASTER Lv.15)", pos = new Vector2(245, -420), size = new Vector2(450, 290), color = new Color(0.28f, 0.12f, 0.52f) });
        }

        public bool IsDoorUnlocked(string id)
        {
            var core = ArcadeCore.Instance;
            int plays = core != null ? core.save.totalPlayCount : 0;
            int rate = core != null ? core.save.deluxeRating : 0;

            if (id == "BLUE") return true;
            if (id == "WHITE") return plays >= 2;
            if (id == "PURPLE") return plays >= 4;
            if (id == "BLACK") return plays >= 6;
            if (id == "YELLOW") return plays >= 8;
            if (id == "RED") return rate >= 10000;
            if (id == "PRISM") return clearedIds.Contains("BLUE") && clearedIds.Contains("WHITE") && clearedIds.Contains("PURPLE") && clearedIds.Contains("BLACK") && clearedIds.Contains("YELLOW") && clearedIds.Contains("RED");
            if (id == "K1") return clearedIds.Contains("PRISM");
            if (id == "HOPE") return clearedIds.Contains("K1");
            if (id == "K2") return clearedIds.Contains("HOPE");
            return false;
        }

        public void GetRelaxation(string id, out int life, out string diffLabel)
        {
            int plays = ArcadeCore.Instance != null ? ArcadeCore.Instance.save.totalPlayCount : 0;
            if (id == "HOPE") { life = plays >= 15 ? 10 : 1; diffLabel = "MASTER以上"; return; }
            if (id == "K2") { life = plays >= 15 ? 10 : 5; diffLabel = "MASTER以上 (後半LIFE300)"; return; }

            if (plays >= 25) { life = 999; diffLabel = "全難易度(BASIC〜)"; }
            else if (plays >= 15) { life = 100; diffLabel = "EXPERT以上"; }
            else if (plays >= 10) { life = 50; diffLabel = "MASTER以上"; }
            else if (plays >= 6) { life = 30; diffLabel = "MASTER以上"; }
            else if (plays >= 3) { life = 10; diffLabel = "MASTER以上"; }
            else { life = 1; diffLabel = "MASTER限定(初期)"; }
        }
        public void StartDoor(KaleidxDoorInfo d)
        {
            var core = ArcadeCore.Instance;
            if (core != null) core.currentMode = ArcadeModeType.Kaleidxscope;
            activeDoor = d;
            trackIndex = 1;
            isSecondHalf = false;
            phaseTimer = 160f;
            GetRelaxation(d.id, out int life, out string diffLabel);
            currentLife = life;
            archModal.SetActive(false);

            if (d.id == "K2")
            {
                ShowEvent("【希望の鍵 認証】Re:MASTER Lv.15 昇格！\n『Xaleid◆scopiX』 - xi -\n前半戦スタート！カウントダウン終了まで耐え抜け！", new Color(0.1f, 0.02f, 0.2f, 0.97f), 3.2f);
            }
            else
            {
                ShowEvent($"扉が開く — {d.title.Replace("\n", " ")} —\n初期LIFE: {currentLife} ({diffLabel}) / 回復なし\n最奥BOSS: {d.bossSong}", new Color(0.15f, 0.05f, 0.35f, 0.96f), 3.0f);
            }
        }

        private void Update()
        {
            var core = ArcadeCore.Instance;
            bool isK = core != null && core.currentMode == ArcadeModeType.Kaleidxscope && activeDoor != null;
            if (hudBar != null) hudBar.SetActive(isK);
            if (!isK) return;

            if (activeDoor.id == "K2" && !isSecondHalf && phaseTimer > 0f)
            {
                phaseTimer -= Time.deltaTime;
                if (phaseTimer <= 0f)
                {
                    isSecondHalf = true;
                    currentLife = 300;
                    ShowEvent("―― まだ、終わらない ――\n【Xaleid◆scopiX 後半戦突入】\n後半専用LIFE: 300 に変化！CRITICAL PERFECT以外減少！", new Color(0.45f, 0.02f, 0.25f, 0.98f), 3.5f);
                }
            }

            int maxT = activeDoor.id == "K2" ? 1 : 3;
            string extra = (activeDoor.id == "K2") ? (isSecondHalf ? " [後半戦:C-PERFECT限定]" : $" [前半残り:{Mathf.CeilToInt(phaseTimer)}秒]") : "";
            hudText.text = $"[KALEIDXSCOPE] TRACK {trackIndex}/{maxT} | LIFE: {currentLife}{extra}";
        }

        private void OnSceneLoaded(Scene sc, LoadSceneMode mode)
        {
            var core = ArcadeCore.Instance;
            if (core == null || core.currentMode != ArcadeModeType.Kaleidxscope || activeDoor == null) return;

            if (sc.name.Contains("Result") && !sc.name.Contains("Total"))
            {
                StartCoroutine(HandleDoorResult());
            }
        }

        private IEnumerator HandleDoorResult()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            if (currentLife <= 0)
            {
                ShowEvent("FAILED — 扉が固く閉じた —\nLIFEが0になり強制終了しました。", new Color(0.35f, 0.02f, 0.05f, 0.97f), 3.5f);
                ArcadeCore.Instance.currentMode = ArcadeModeType.Normal;
                yield break;
            }

            int maxT = activeDoor.id == "K2" ? 1 : 3;
            if (trackIndex < maxT)
            {
                trackIndex++;
                ShowEvent($"領域突破 (回復なし) → 残りLIFE: {currentLife}\n次は TRACK {trackIndex}/{maxT} へ！", new Color(0.15f, 0.05f, 0.35f, 0.96f), 2.8f);
            }
            else
            {
                if (!clearedIds.Contains(activeDoor.id)) clearedIds.Add(activeDoor.id);

                if (activeDoor.id == "PRISM")
                {
                    ShowEvent("【WARNING】システムに異常が確認されました\nプリズムタワー制覇後、背景にノイズが走る…\n『KALEIDXSCOPE (1回目)』が出現しました！", new Color(0.25f, 0.0f, 0.0f, 0.98f), 4.0f);
                }
                else if (activeDoor.id == "K1")
                {
                    ShowEvent("STOP ERROR: 110112050904241903151605\n「サイゴノキボウ」が発見されました。\n7つ目の扉『希望の扉』が開放されました！", new Color(0.02f, 0.12f, 0.48f, 0.98f), 4.5f);
                }
                else if (activeDoor.id == "HOPE")
                {
                    ShowEvent("★ 希望の扉 制覇！『AFTER PANDORA』解禁 ★\n『希望の鍵』を獲得しました！\n最終章『Xaleid◆scopiX』への再起動が可能です！", new Color(0.45f, 0.32f, 0.05f, 0.98f), 4.2f);
                }
                else if (activeDoor.id == "K2")
                {
                    ShowEvent("★ KALEIDXSCOPE 完全制覇！7sRef 救済完了 ★\n『Xaleid◆scopiX』完走！\nEXTRA TRACK『Ref:rain (for 7th Heaven)』＆パートナー『リズ』獲得！", new Color(0.55f, 0.42f, 0.1f, 0.99f), 5.0f);
                }
                else
                {
                    ShowEvent($"★ {activeDoor.title.Replace("\n", " ")} 制覇！ ★\nボス曲『{activeDoor.bossSong}』解禁！", new Color(0.35f, 0.12f, 0.55f, 0.96f), 3.5f);
                }
                ArcadeCore.Instance.currentMode = ArcadeModeType.Normal;
            }
        }
              private void ShowEvent(string msg, Color col, float dur)
        {
            StopAllCoroutines();
            StartCoroutine(EventRoutine(msg, col, dur));
        }

        private IEnumerator EventRoutine(string msg, Color col, float dur)
        {
            eventBg.color = col;
            eventText.text = msg;
            eventOverlay.SetActive(true);
            yield return new WaitForSecondsRealtime(dur);
            eventOverlay.SetActive(false);
        }

        private void BuildUI()
        {
            var cGo = new GameObject("KaleidxCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10004;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            var openBtn = MakePanel(cGo.transform, new Vector2(360, 675), new Vector2(310, 62), new Color(0.45f, 0.15f, 0.75f, 0.94f));
            openBtn.AddComponent<Button>().onClick.AddListener(() => { RebuildArches(); archModal.SetActive(true); });
            MakeText(openBtn.transform, "KALEIDXSCOPE(扉)", Vector2.zero, 20, Color.white);

            hudBar = MakePanel(cGo.transform, new Vector2(-180, 675), new Vector2(680, 62), new Color(0.18f, 0.05f, 0.35f, 0.94f));
            hudText = MakeText(hudBar.transform, "", Vector2.zero, 21, Color.cyan);
            hudBar.SetActive(false);

            archModal = MakePanel(cGo.transform, Vector2.zero, new Vector2(1040, 1820), new Color(0.05f, 0.02f, 0.12f, 0.99f));
            MakeText(archModal.transform, "✦ KALEIDXSCOPE — 万華鏡の扉配置 — ✦", new Vector2(0, 845), 36, Color.magenta);

            var rGo = new GameObject("ArchRoot");
            rGo.transform.SetParent(archModal.transform, false);
            archRoot = rGo.transform;

            var simBtn = MakePanel(archModal.transform, new Vector2(-230, -835), new Vector2(440, 72), new Color(0.2f, 0.45f, 0.75f));
            simBtn.AddComponent<Button>().onClick.AddListener(() =>
            {
                if (ArcadeCore.Instance != null) { ArcadeCore.Instance.save.totalPlayCount += 3; ArcadeCore.Instance.Save(); }
                RebuildArches();
            });
            MakeText(simBtn.transform, "経過日数(プレイ回数+3)を進めて緩和", Vector2.zero, 19, Color.white);

            var closeBtn = MakePanel(archModal.transform, new Vector2(260, -835), new Vector2(360, 72), Color.gray);
            closeBtn.AddComponent<Button>().onClick.AddListener(() => archModal.SetActive(false));
            MakeText(closeBtn.transform, "閉じる", Vector2.zero, 26, Color.white);
            archModal.SetActive(false);

            eventOverlay = MakePanel(cGo.transform, Vector2.zero, new Vector2(1080, 1920), new Color(0f, 0f, 0f, 0.95f));
            eventBg = eventOverlay.GetComponent<Image>();
            eventText = MakeText(eventOverlay.transform, "", Vector2.zero, 34, Color.yellow);
            eventOverlay.SetActive(false);
        }

        private void RebuildArches()
        {
            foreach (Transform ch in archRoot) Destroy(ch.gameObject);
            int plays = ArcadeCore.Instance != null ? ArcadeCore.Instance.save.totalPlayCount : 0;
            MakeText(archRoot, $"累計プレイ回数(経過日数): {plays}回 (回数に応じてLIFE 1→10→30→50→100→999に緩和)", new Vector2(0, 775), 21, Color.cyan);

            foreach (var d in doors)
            {
                var item = d;
                bool unlocked = IsDoorUnlocked(item.id);
                bool cleared = clearedIds.Contains(item.id);
                GetRelaxation(item.id, out int rLife, out string rDiff);

                var outer = MakePanel(archRoot, item.pos, item.size, unlocked ? item.color : new Color(0.16f, 0.16f, 0.2f));
                var inner = MakePanel(outer.transform, new Vector2(0, -6), new Vector2(item.size.x - 20, item.size.y - 24), new Color(0.06f, 0.04f, 0.1f, 0.94f));

                string tag = cleared ? "【★制覇済★】" : (unlocked ? "【開放済】" : "🔒【封印中】");
                string txt = unlocked ? $"{tag}\n{item.title}\nLIFE:{rLife} ({rDiff})" : $"{tag}\n{item.title}\n<size=16>{item.unlockHint}</size>";
                MakeText(inner.transform, txt, Vector2.zero, 19, unlocked ? Color.white : Color.gray);

                outer.AddComponent<Button>().onClick.AddListener(() =>
                {
                    if (!unlocked) { ShowEvent("🔒 扉は固く閉ざされている\n" + item.unlockHint, new Color(0.2f, 0.05f, 0.25f, 0.96f), 2.5f); return; }
                    StartDoor(item);
                });
            }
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
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(960, 400);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }
    }
}
