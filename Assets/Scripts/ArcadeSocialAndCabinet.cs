using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    [Serializable]
    public class FriendEntry
    {
        public string name;
        public int rating;
        public float rivalAch;
        public string favSong;
        public bool isManualFriend;
        public bool isRival;
        public bool isParty;
    }

    public class ArcadeSocialAndCabinet : MonoBehaviour
    {
        public static ArcadeSocialAndCabinet Instance { get; private set; }

        public List<FriendEntry> friends = new List<FriendEntry>();
        public bool isMultiActive = false;
        public bool isManualPartyMode = false;
        public float selectTimer = 99f;
        private float idleSec = 0f;
        private bool autoPicked = false;

        private GameObject titlePanel;
        private GameObject cautionPanel;
        private GameObject selectHudGroup;
        private Text timerText;
        private Text rivalListText;
        private Text categoryText;
        private Image categoryBg;
        private Image songFrameBg;
        private Text songFrameText;
        private GameObject socialModal;
        private Transform friendContainer;
        private Text mileHeaderText;
        private InputField customFriendInput;
        private GameObject catModal;
        private Transform catContainer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeSocialAndCabinet");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeSocialAndCabinet>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitFriends();
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
            titlePanel.SetActive(true);
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void InitFriends()
        {
            friends.Add(new FriendEntry { name = "ＫＡＮＡＤＥ (自動)", rating = 15840, rivalAch = 100.8920f, favSong = "Xaleid◆scopiX", isManualFriend = false, isRival = true, isParty = true });
            friends.Add(new FriendEntry { name = "ＲＡＳ★７７ (自動)", rating = 14920, rivalAch = 100.4150f, favSong = "居並ぶ穀物と溜息まじりの運送屋", isManualFriend = false, isRival = true, isParty = false });
            friends.Add(new FriendEntry { name = "ＳＡＬＴ＿Ｐ (自動)", rating = 13650, rivalAch = 99.7800f, favSong = "系ぎて", isManualFriend = false, isRival = true, isParty = false });
        }

        private void OnSceneLoaded(Scene sc, LoadSceneMode mode)
        {
            bool isSelect = sc.name.Contains("List") || sc.name.Contains("Select");
            if (selectHudGroup != null) selectHudGroup.SetActive(isSelect);
            idleSec = 0f;
            autoPicked = false;

            var core = ArcadeCore.Instance;
            bool isFreedom = core != null && core.currentMode == ArcadeModeType.Freedom;
            if (isFreedom) isMultiActive = false;

            if (isSelect) selectTimer = isFreedom ? 600f : 99f;

            if (sc.name.Contains("Result") && !sc.name.Contains("Total") && core != null)
            {
                core.save.mileBalance += isMultiActive ? 250 : 100;
                core.Save();
            }
        }
        private void Update()
        {
            var core = ArcadeCore.Instance;
            bool isFreedom = core != null && core.currentMode == ArcadeModeType.Freedom;
            string sc = SceneManager.GetActiveScene().name;
            bool isSelect = sc.Contains("List") || sc.Contains("Select");

            if (selectHudGroup != null) selectHudGroup.SetActive(isSelect);
            if (!isSelect) return;

            if (isFreedom)
            {
                float fSec = ArcadeFreedomMode.Instance != null ? ArcadeFreedomMode.Instance.remainingSeconds : 600f;
                timerText.text = $"FREEDOM\n{Mathf.FloorToInt(fSec / 60f):00}:{Mathf.FloorToInt(fSec % 60f):00}";
            }
            else
            {
                if (selectTimer > 0f) selectTimer = Mathf.Max(0f, selectTimer - Time.deltaTime);
                timerText.text = $"TIME\n{Mathf.CeilToInt(selectTimer):00}";
            }

            var rivals = friends.Where(x => x.isRival).Take(3).ToList();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("◆ RIVAL SCORE (最大3人) ◆");
            foreach (var r in rivals) sb.AppendLine($"{r.name}: {r.rivalAch:F4}%");
            rivalListText.text = sb.ToString();

            if (!isFreedom && isMultiActive && !isManualPartyMode && !autoPicked)
            {
                if (Input.touchCount > 0 || Input.GetMouseButtonDown(0)) idleSec = 0f;
                else
                {
                    idleSec += Time.deltaTime;
                    if (idleSec >= 5.0f)
                    {
                        autoPicked = true;
                        var party = friends.Where(x => x.isParty).ToList();
                        if (party.Count > 0)
                        {
                            var pick = party[UnityEngine.Random.Range(0, party.Count)];
                            categoryText.text = $"★ ランダム順選曲：{pick.name} が『{pick.favSong}』を選曲！ ★";
                        }
                    }
                }
            }
        }

        private void BuildUI()
        {
            var cGo = new GameObject("SocialCabinetCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10007;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            selectHudGroup = new GameObject("SelectHudGroup");
            selectHudGroup.transform.SetParent(cGo.transform, false);

            var tBox = MakePanel(selectHudGroup.transform, new Vector2(-415, 535), new Vector2(200, 95), new Color(0.95f, 0.35f, 0.1f, 0.94f));
            timerText = MakeText(tBox.transform, "TIME\n99", Vector2.zero, 26, Color.white);

            var rBox = MakePanel(selectHudGroup.transform, new Vector2(265, 515), new Vector2(510, 155), new Color(0.05f, 0.08f, 0.16f, 0.92f));
            rivalListText = MakeText(rBox.transform, "", Vector2.zero, 21, Color.white);

            var cBar = MakePanel(selectHudGroup.transform, new Vector2(0, 390), new Vector2(1040, 76), new Color(0.45f, 0.12f, 0.22f, 0.95f));
            categoryBg = cBar.GetComponent<Image>();
            categoryText = MakeText(cBar.transform, "[ジャンル] maimai (タップで全カテゴリー・独立宴会場切替)", Vector2.zero, 21, Color.yellow);
            cBar.AddComponent<Button>().onClick.AddListener(() => { OpenCatGroup("ジャンル"); catModal.SetActive(true); });

            var fBar = MakePanel(selectHudGroup.transform, new Vector2(0, 325), new Vector2(1040, 38), new Color(0.55f, 0.15f, 0.75f, 0.94f));
            songFrameBg = fBar.GetComponent<Image>();
            songFrameText = MakeText(fBar.transform, "楽曲枠: MASTER 仕様 (S未満枠色変化なし / S〜SSS+枠対応)", Vector2.zero, 18, Color.white);
            selectHudGroup.SetActive(false);

            var shopBtn = MakePanel(cGo.transform, new Vector2(-360, -840), new Vector2(310, 95), new Color(0.9f, 0.55f, 0.1f, 0.94f));
            shopBtn.AddComponent<Button>().onClick.AddListener(() => { RefreshSocialModal(); socialModal.SetActive(true); });
            MakeText(shopBtn.transform, "MILEショップ / 2倍・3倍券\nフレンド・マルチ設定", Vector2.zero, 21, Color.white);

            BuildSocialModal(cGo.transform);
            BuildCategoryModal(cGo.transform);
            BuildTitleAndCaution(cGo.transform);
        }

        private void BuildSocialModal(Transform parent)
        {
            socialModal = MakePanel(parent, Vector2.zero, new Vector2(980, 1660), new Color(0.06f, 0.08f, 0.15f, 0.99f));
            MakeText(socialModal.transform, "◆ MILEショップ・2倍/3倍券・フレンドマルチ ◆", new Vector2(0, 760), 34, Color.yellow);
            mileHeaderText = MakeText(socialModal.transform, "", new Vector2(0, 685), 24, Color.cyan);

            MakeBtn(socialModal.transform, "マルチ参加券 (500 MILE)", new Vector2(-300, 595), new Vector2(285, 72), new Color(0.15f, 0.55f, 0.85f), () => BuyShop("MULTI", 500));
            MakeBtn(socialModal.transform, "ちほー2倍券 (200 MILE)", new Vector2(0, 595), new Vector2(285, 72), new Color(0.2f, 0.65f, 0.4f), () => BuyShop("2X", 200));
            MakeBtn(socialModal.transform, "ちほー3倍券 (300 MILE)", new Vector2(300, 595), new Vector2(285, 72), new Color(0.85f, 0.45f, 0.15f), () => BuyShop("3X", 300));

            customFriendInput = MakeInput(socialModal.transform, "身内・知り合いフレンド名を入力", new Vector2(-160, 495), new Vector2(560, 68));
            MakeBtn(socialModal.transform, "＋手動フレンド追加", new Vector2(280, 495), new Vector2(280, 68), new Color(0.15f, 0.7f, 0.35f), () =>
            {
                if (friends.Count >= 6) return;
                string fName = string.IsNullOrWhiteSpace(customFriendInput.text) ? "身内フレンド" : customFriendInput.text;
                friends.Add(new FriendEntry { name = fName + " (身内)", rating = 14500, rivalAch = 100.2000f, favSong = "お気に入り曲", isManualFriend = true, isRival = false, isParty = true });
                customFriendInput.text = "";
                RefreshSocialModal();
            });

            var listGo = new GameObject("FriendRows");
            listGo.transform.SetParent(socialModal.transform, false);
            friendContainer = listGo.transform;

            MakeBtn(socialModal.transform, "★ 選択中のフレンドとマルチ開始 (参加券1枚消費) ★", new Vector2(0, -645), new Vector2(880, 82), new Color(0.85f, 0.25f, 0.55f), () =>
            {
                var core = ArcadeCore.Instance;
                if (core != null && core.currentMode == ArcadeModeType.Freedom) return;
                var party = friends.Where(x => x.isParty).ToList();
                if (party.Count == 0 || core == null || core.save.multiTickets <= 0) return;

                core.save.multiTickets--;
                core.Save();
                isMultiActive = true;
                isManualPartyMode = party.All(x => x.isManualFriend);
                socialModal.SetActive(false);
            });

            MakeBtn(socialModal.transform, "閉じる", new Vector2(0, -745), new Vector2(360, 72), Color.gray, () => socialModal.SetActive(false));
            socialModal.SetActive(false);
        }
        private void BuyShop(string type, int cost)
        {
            var core = ArcadeCore.Instance;
            if (core == null || core.save.mileBalance < cost) return;
            core.save.mileBalance -= cost;
            if (type == "MULTI") core.save.multiTickets++;
            else if (type == "2X") core.save.chihoDistanceKm += 15f;
            else if (type == "3X") core.save.chihoDistanceKm += 30f;
            core.Save();
            RefreshSocialModal();
        }

        private void RefreshSocialModal()
        {
            var core = ArcadeCore.Instance;
            if (core != null) mileHeaderText.text = $"所持MILE: {core.save.mileBalance} MILE  |  マルチ参加券: {core.save.multiTickets} 枚";
            foreach (Transform ch in friendContainer) Destroy(ch.gameObject);

            float y = 375f;
            foreach (var f in friends)
            {
                var item = f;
                var row = MakePanel(friendContainer, new Vector2(0, y), new Vector2(900, 130), new Color(0.12f, 0.16f, 0.26f));
                string ruleNote = item.isManualFriend ? "【身内・知り合い：どちらが選曲してもOK】" : "【自動フレンド：選曲順ランダム】";
                MakeText(row.transform, $"{item.name} (Rating:{item.rating})  達成率:{item.rivalAch:F4}%\n<size=19>{ruleNote}</size>", new Vector2(-175, 0), 21, Color.white);

                MakeBtn(row.transform, item.isRival ? "★ライバル中" : "ライバル登録", new Vector2(220, 30), new Vector2(200, 50), item.isRival ? new Color(0.85f, 0.55f, 0.1f) : Color.gray, () =>
                {
                    if (!item.isRival && friends.Count(x => x.isRival) >= 3) return;
                    item.isRival = !item.isRival;
                    RefreshSocialModal();
                });

                MakeBtn(row.transform, item.isParty ? "♥マルチ同行" : "マルチ誘う", new Vector2(220, -30), new Vector2(200, 50), item.isParty ? new Color(0.8f, 0.2f, 0.5f) : new Color(0.2f, 0.45f, 0.7f), () =>
                {
                    item.isParty = !item.isParty;
                    RefreshSocialModal();
                });
                y -= 148f;
            }
        }

        private void BuildCategoryModal(Transform parent)
        {
            catModal = MakePanel(parent, Vector2.zero, new Vector2(980, 1680), new Color(0.05f, 0.07f, 0.14f, 0.99f));
            MakeText(catModal.transform, "◆ カテゴリー選択 (宴会場は独立) ◆", new Vector2(0, 770), 34, Color.yellow);

            MakeBtn(catModal.transform, "6ジャンル", new Vector2(-360, 685), new Vector2(210, 70), new Color(0.2f, 0.45f, 0.75f), () => OpenCatGroup("ジャンル"));
            MakeBtn(catModal.transform, "ランク別", new Vector2(-120, 685), new Vector2(210, 70), new Color(0.2f, 0.45f, 0.75f), () => OpenCatGroup("ランク別"));
            MakeBtn(catModal.transform, "バージョン別", new Vector2(120, 685), new Vector2(210, 70), new Color(0.2f, 0.45f, 0.75f), () => OpenCatGroup("バージョン別"));
            MakeBtn(catModal.transform, "Lv.1〜15", new Vector2(360, 685), new Vector2(210, 70), new Color(0.2f, 0.45f, 0.75f), () => OpenCatGroup("レベル別"));

            MakeBtn(catModal.transform, "★ 宴会場カテゴリー (独立・レート10000以上開放) ★", new Vector2(0, 595), new Vector2(880, 68), new Color(0.88f, 0.15f, 0.72f), () =>
            {
                var core = ArcadeCore.Instance;
                if (core != null && core.save.deluxeRating < 10000) return;
                categoryText.text = "[宴会場] 宴会場 (UTAGE)";
                categoryBg.color = new Color(0.55f, 0.1f, 0.45f, 0.95f);
                songFrameBg.color = new Color(0.88f, 0.15f, 0.72f, 0.94f);
                songFrameText.text = "楽曲枠: 宴会場 (UTAGE) 特殊枠";
                catModal.SetActive(false);
            });

            var cGo = new GameObject("CatRows");
            cGo.transform.SetParent(catModal.transform, false);
            catContainer = cGo.transform;

            MakeBtn(catModal.transform, "閉じる", new Vector2(0, -760), new Vector2(360, 72), Color.gray, () => catModal.SetActive(false));
            catModal.SetActive(false);
        }

        private void OpenCatGroup(string grp)
        {
            foreach (Transform ch in catContainer) Destroy(ch.gameObject);
            string[] items = new string[] { "POPS＆アニメ", "niconico＆ボーカロイド", "東方Project", "ゲーム＆バラエティ", "maimai", "オンゲキ＆CHUNITHM" };
            if (grp == "ランク別") items = new string[] { "SSS+", "SSS", "SS+", "SS", "S+", "S", "AAA", "AA", "A", "BBB以下", "未プレイ" };
            else if (grp == "バージョン別") items = new string[] { "maimai", "GreeN", "ORANGE", "PiNK", "MURASAKi", "MiLK", "FiNALE", "でらっくす", "Splash", "UNiVERSE", "FESTiVAL", "BUDDiES", "PRiSM", "MAGiCAL" };
            else if (grp == "レベル別") items = new string[] { "Lv.1", "Lv.2", "Lv.3", "Lv.4", "Lv.5", "Lv.6", "Lv.7", "Lv.7+", "Lv.8", "Lv.8+", "Lv.9", "Lv.9+", "Lv.10", "Lv.10+", "Lv.11", "Lv.11+", "Lv.12", "Lv.12+", "Lv.13", "Lv.13+", "Lv.14", "Lv.14+", "Lv.15" };

            bool twoCol = items.Length > 11;
            for (int i = 0; i < items.Length; i++)
            {
                string label = items[i];
                float x = twoCol ? ((i % 2 == 0) ? -225f : 225f) : 0f;
                float y = 500f - ((twoCol ? i / 2 : i) * (twoCol ? 95f : 105f));
                MakeBtn(catContainer, label, new Vector2(x, y), new Vector2(twoCol ? 420f : 860f, 80f), new Color(0.25f, 0.35f, 0.65f), () =>
                {
                    categoryText.text = $"[{grp}] {label}";
                    catModal.SetActive(false);
                });
            }
        }

        private void BuildTitleAndCaution(Transform parent)
        {
            titlePanel = MakePanel(parent, Vector2.zero, new Vector2(1080, 1920), new Color(0.04f, 0.1f, 0.26f, 0.99f));
            MakeText(titlePanel.transform, "ALL.Net [ONLINE]   |   Aime   |   100YEN   CREDIT(S) 1", new Vector2(0, 895), 24, Color.cyan);
            MakeText(titlePanel.transform, "maimai でらっくす\nMAGiCAL", new Vector2(0, 420), 86, Color.yellow);
            MakeText(titlePanel.transform, "SEGA", new Vector2(0, 220), 36, Color.white);

            MakeBtn(titlePanel.transform, "【 Aimeカードをタッチしてください 】\n<size=22>Aime / バナパスポート / おサイフケータイ 対応 (サーバー認証)</size>", new Vector2(0, -140), new Vector2(840, 150), new Color(0.1f, 0.55f, 0.95f), () =>
            {
                titlePanel.SetActive(false);
                cautionPanel.SetActive(true);
                ArcadeAimeAndRating.Instance?.OpenAimeReader();
            });

            MakeBtn(titlePanel.transform, "ゲストでプレイ (画面をタッチしてスタート)", new Vector2(0, -340), new Vector2(760, 110), new Color(0.95f, 0.35f, 0.55f), () =>
            {
                titlePanel.SetActive(false);
                cautionPanel.SetActive(true);
                ArcadePartnerVoice.Instance?.Speak("login");
            });

            cautionPanel = MakePanel(parent, Vector2.zero, new Vector2(1080, 1920), new Color(0.06f, 0.06f, 0.1f, 0.99f));
            MakeText(cautionPanel.transform, "◆ ゲームプレイの注意事項 ◆", new Vector2(0, 640), 46, Color.yellow);
            MakeText(cautionPanel.transform, "1. 画面やボタンを強く叩きすぎないでください。\n2. プレイ中は周囲の人や物にぶつからないようご注意ください。\n3. ヘッドホン使用時は音量にご注意ください。", new Vector2(0, 160), 30, Color.white);
            MakeBtn(cautionPanel.transform, "確認してスタート (OK)", new Vector2(0, -440), new Vector2(640, 115), new Color(0.15f, 0.7f, 0.35f), () => cautionPanel.SetActive(false));
            cautionPanel.SetActive(false);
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
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(920, 260);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }

        private void MakeBtn(Transform p, string label, Vector2 pos, Vector2 size, Color col, UnityEngine.Events.UnityAction act)
        {
            var g = MakePanel(p, pos, size, col);
            g.AddComponent<Button>().onClick.AddListener(act);
            MakeText(g.transform, label, Vector2.zero, 22, Color.white);
        }

        private InputField MakeInput(Transform p, string ph, Vector2 pos, Vector2 size)
        {
            var g = MakePanel(p, pos, size, Color.white);
            var inp = g.AddComponent<InputField>();
            inp.textComponent = MakeText(g.transform, "", Vector2.zero, 24, Color.black);
            inp.placeholder = MakeText(g.transform, ph, Vector2.zero, 22, Color.gray);
            return inp;
        }
    }
}
