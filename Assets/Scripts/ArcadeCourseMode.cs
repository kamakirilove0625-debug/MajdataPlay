using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    [Serializable]
    public class OfficialCourseData
    {
        public string title;
        public string tracksDesc;
        public int maxLife;
        public int greatDmg;
        public int goodDmg;
        public int missDmg;
        public int recovery;
        public bool instantFailOnZero;
        public bool isRandomCourse;
        public string difficultyTag;
        public string levelRangeLabel;
    }

    public class ArcadeCourseMode : MonoBehaviour
    {
        public static ArcadeCourseMode Instance { get; private set; }

        public List<OfficialCourseData> courses = new List<OfficialCourseData>();
        public OfficialCourseData activeCourse;
        public List<string> rolledRandomTracks = new List<string>();
        public int currentTrack = 1;
        public int currentLife = 0;

        private GameObject hudBar;
        private Text hudText;
        private GameObject courseModal;
        private GameObject resultBanner;
        private Text resultBannerText;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeCourseMode");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeCourseMode>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitCourses();
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void InitCourses()
        {
            courses.Add(new OfficialCourseData { title = "初段", tracksDesc = "4曲連続 (LIFE 350 / 回復+20)", maxLife = 350, greatDmg = 0, goodDmg = 2, missDmg = 5, recovery = 20, instantFailOnZero = false, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "五段", tracksDesc = "4曲連続 (LIFE 700 / 回復+50)", maxLife = 700, greatDmg = 2, goodDmg = 2, missDmg = 5, recovery = 50, instantFailOnZero = false, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "八段", tracksDesc = "4曲連続 (LIFE 700 / 回復+20)", maxLife = 700, greatDmg = 2, goodDmg = 2, missDmg = 5, recovery = 20, instantFailOnZero = false, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "九段", tracksDesc = "4曲連続 (LIFE 800 / 回復+30)", maxLife = 800, greatDmg = 2, goodDmg = 2, missDmg = 5, recovery = 30, instantFailOnZero = false, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "十段", tracksDesc = "4曲連続 (LIFE 900 / 回復+30)", maxLife = 900, greatDmg = 2, goodDmg = 2, missDmg = 5, recovery = 30, instantFailOnZero = false, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "真十段", tracksDesc = "4曲連続 (LIFE 50 / 即閉店 / 回復+10)", maxLife = 50, greatDmg = 2, goodDmg = 3, missDmg = 5, recovery = 10, instantFailOnZero = true, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "真皆伝", tracksDesc = "4曲連続 (LIFE 50 / 即閉店 / 回復+5)", maxLife = 50, greatDmg = 2, goodDmg = 3, missDmg = 5, recovery = 5, instantFailOnZero = true, difficultyTag = "NORMAL" });
            courses.Add(new OfficialCourseData { title = "裏皆伝", tracksDesc = "4曲連続 (LIFE 10 / 即閉店 / 回復0)", maxLife = 10, greatDmg = 1, goodDmg = 3, missDmg = 10, recovery = 0, instantFailOnZero = true, difficultyTag = "NORMAL" });

            courses.Add(new OfficialCourseData { title = "ランダム [EXP] 初級", tracksDesc = "EXPERT Lv.7〜8+ 4曲 (LIFE 200 / 回復+20 / 即閉店)", maxLife = 200, greatDmg = 0, goodDmg = 2, missDmg = 5, recovery = 20, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "EXPERT", levelRangeLabel = "EXP Lv.7〜8+" });
            courses.Add(new OfficialCourseData { title = "ランダム [EXP] 中級", tracksDesc = "EXPERT Lv.9〜10+ 4曲 (LIFE 200 / 回復+20 / 即閉店)", maxLife = 200, greatDmg = 1, goodDmg = 2, missDmg = 5, recovery = 20, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "EXPERT", levelRangeLabel = "EXP Lv.9〜10+" });
            courses.Add(new OfficialCourseData { title = "ランダム [EXP] 上級", tracksDesc = "EXPERT Lv.11〜12 4曲 (LIFE 300 / 回復+20 / 即閉店)", maxLife = 300, greatDmg = 2, goodDmg = 3, missDmg = 5, recovery = 20, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "EXPERT", levelRangeLabel = "EXP Lv.11〜12" });
            courses.Add(new OfficialCourseData { title = "ランダム [EXP] 超上級", tracksDesc = "EXPERT Lv.12+〜13+ 4曲 (LIFE 100 / 回復+10 / 即閉店)", maxLife = 100, greatDmg = 2, goodDmg = 3, missDmg = 5, recovery = 10, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "EXPERT", levelRangeLabel = "EXP Lv.12+〜13+" });

            courses.Add(new OfficialCourseData { title = "ランダム [MAS] 初級", tracksDesc = "MASTER Lv.10〜11+ 4曲 (LIFE 200 / 回復+20 / 即閉店)", maxLife = 200, greatDmg = 0, goodDmg = 2, missDmg = 5, recovery = 20, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "MASTER", levelRangeLabel = "MAS Lv.10〜11+" });
            courses.Add(new OfficialCourseData { title = "ランダム [MAS] 中級", tracksDesc = "MASTER Lv.12〜12+ 4曲 (LIFE 200 / 回復+20 / 即閉店)", maxLife = 200, greatDmg = 1, goodDmg = 2, missDmg = 5, recovery = 20, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "MASTER", levelRangeLabel = "MAS Lv.12〜12+" });
            courses.Add(new OfficialCourseData { title = "ランダム [MAS] 上級", tracksDesc = "MASTER Lv.13〜13+ 4曲 (LIFE 300 / 回復+20 / 即閉店)", maxLife = 300, greatDmg = 2, goodDmg = 3, missDmg = 5, recovery = 20, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "MASTER", levelRangeLabel = "MAS Lv.13〜13+" });
            courses.Add(new OfficialCourseData { title = "ランダム [MAS] 超上級", tracksDesc = "MASTER Lv.14〜14+ 4曲 (LIFE 100 / 回復+10 / 即閉店)", maxLife = 100, greatDmg = 2, goodDmg = 3, missDmg = 5, recovery = 10, instantFailOnZero = true, isRandomCourse = true, difficultyTag = "MASTER", levelRangeLabel = "MAS Lv.14〜14+" });
        }
        public void StartCourse(OfficialCourseData c)
        {
            var core = ArcadeCore.Instance;
            if (core != null) core.currentMode = ArcadeModeType.Course;
            activeCourse = c;
            currentTrack = 1;
            currentLife = c.maxLife;
            courseModal.SetActive(false);

            if (c.isRandomCourse)
            {
                rolledRandomTracks.Clear();
                for (int i = 1; i <= 4; i++)
                {
                    int rndId = UnityEngine.Random.Range(100, 999);
                    rolledRandomTracks.Add($"[{c.levelRangeLabel}] RANDOM #{rndId}");
                }
                ShowBanner($"★ {c.title} 抽選完了！ ★\n1曲目: {rolledRandomTracks[0]}\n初期LIFE: {currentLife} (0で即閉店)");
            }
            else
            {
                ShowBanner($"段位認定【{c.title}】開始！\n初期LIFE: {currentLife} / 全4トラック");
            }
        }

        private void OnSceneLoaded(Scene sc, LoadSceneMode mode)
        {
            var core = ArcadeCore.Instance;
            if (core == null || core.currentMode != ArcadeModeType.Course || activeCourse == null) return;

            if (sc.name.Contains("Result") && !sc.name.Contains("Total"))
            {
                StartCoroutine(HandleCourseTrackEnd());
            }
        }

        private IEnumerator HandleCourseTrackEnd()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            if (currentLife <= 0)
            {
                ShowBanner($"段位認定【{activeCourse.title}】不合格...\nLIFEが0になりました。");
                ArcadeCore.Instance.currentMode = ArcadeModeType.Normal;
                yield break;
            }

            if (currentTrack < 4)
            {
                currentTrack++;
                currentLife = Mathf.Min(activeCourse.maxLife, currentLife + activeCourse.recovery);
                string nextInfo = activeCourse.isRandomCourse && rolledRandomTracks.Count >= currentTrack
                    ? $"\n次曲抽選: {rolledRandomTracks[currentTrack - 1]}"
                    : "";
                ShowBanner($"TRACK CLEAR! (回復 +{activeCourse.recovery})\n次は TRACK {currentTrack}/4  |  残りLIFE: {currentLife}{nextInfo}");
            }
            else
            {
                ShowBanner($"★ {activeCourse.title} 合格！ ★\n最終残LIFE: {currentLife} / 認定証獲得！");
                ArcadeCore.Instance.currentMode = ArcadeModeType.Normal;
            }
        }

        private void ShowBanner(string msg)
        {
            StopAllCoroutines();
            StartCoroutine(BannerRoutine(msg));
        }

        private IEnumerator BannerRoutine(string msg)
        {
            resultBannerText.text = msg;
            resultBanner.SetActive(true);
            yield return new WaitForSecondsRealtime(3.0f);
            resultBanner.SetActive(false);
        }

        private void BuildUI()
        {
            var cGo = new GameObject("CourseModeCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10003;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            var openBtn = MakePanel(cGo.transform, new Vector2(360, 745), new Vector2(310, 62), new Color(0.8f, 0.45f, 0.1f, 0.94f));
            openBtn.AddComponent<Button>().onClick.AddListener(() => courseModal.SetActive(!courseModal.activeSelf));
            MakeText(openBtn.transform, "段位・ランダム段位選択", Vector2.zero, 20, Color.white);

            hudBar = MakePanel(cGo.transform, new Vector2(-180, 745), new Vector2(680, 62), new Color(0.3f, 0.15f, 0.05f, 0.94f));
            hudText = MakeText(hudBar.transform, "", Vector2.zero, 22, Color.yellow);
            hudBar.SetActive(false);

            courseModal = MakePanel(cGo.transform, Vector2.zero, new Vector2(1020, 1760), new Color(0.1f, 0.07f, 0.04f, 0.98f));
            MakeText(courseModal.transform, "◆ 段位認定 ＆ ランダム段位(EXP/MAS) ◆", new Vector2(0, 815), 34, Color.yellow);

            float startY = 700f;
            for (int i = 0; i < courses.Count; i++)
            {
                var item = courses[i];
                float posX = (i % 2 == 0) ? -245f : 245f;
                int rowIdx = i / 2;
                float posY = startY - (rowIdx * 170f);

                Color rowCol = new Color(0.65f, 0.35f, 0.1f);
                if (item.difficultyTag == "EXPERT") rowCol = new Color(0.82f, 0.18f, 0.25f);
                else if (item.difficultyTag == "MASTER") rowCol = new Color(0.52f, 0.18f, 0.75f);

                var row = MakePanel(courseModal.transform, new Vector2(posX, posY), new Vector2(465, 148), rowCol);
                row.AddComponent<Button>().onClick.AddListener(() => StartCourse(item));
                MakeText(row.transform, $"【{item.title}】\n<size=18>{item.tracksDesc}</size>", Vector2.zero, 22, Color.white);
            }

            var closeBtn = MakePanel(courseModal.transform, new Vector2(0, -795), new Vector2(360, 72), Color.gray);
            closeBtn.AddComponent<Button>().onClick.AddListener(() => courseModal.SetActive(false));
            MakeText(closeBtn.transform, "閉じる", Vector2.zero, 26, Color.white);
            courseModal.SetActive(false);

            resultBanner = MakePanel(cGo.transform, Vector2.zero, new Vector2(960, 420), new Color(0.25f, 0.12f, 0.02f, 0.96f));
            resultBannerText = MakeText(resultBanner.transform, "", Vector2.zero, 32, Color.yellow);
            resultBanner.SetActive(false);
        }

        private void Update()
        {
            var core = ArcadeCore.Instance;
            bool isCourse = core != null && core.currentMode == ArcadeModeType.Course && activeCourse != null;
            if (hudBar != null) hudBar.SetActive(isCourse);
            if (isCourse)
            {
                hudText.text = $"[段位: {activeCourse.title}] TRACK {currentTrack}/4 | LIFE: {currentLife}/{activeCourse.maxLife}";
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
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(450, 260);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }
    }
}
