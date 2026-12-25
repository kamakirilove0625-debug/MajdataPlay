using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    [Serializable]
    public class PartnerLineData
    {
        public string id;
        public string name;
        public string cv;
        public string login;
        public string select;
        public string start;
        public string clearS;
        public string clearSSS;
        public string touch;
    }

    public class ArcadePartnerVoice : MonoBehaviour
    {
        public static ArcadePartnerVoice Instance { get; private set; }
        public List<PartnerLineData> partners = new List<PartnerLineData>();
        public string currentPartnerId = "DERAKKUMA";

        private AudioSource audioSrc;
        private GameObject subPanel;
        private Text nameText;
        private Text lineText;
        private GameObject selectModal;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadePartnerVoice");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadePartnerVoice>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSrc = gameObject.AddComponent<AudioSource>();
            currentPartnerId = PlayerPrefs.GetString("SelectedPartner", "DERAKKUMA");
            InitPartners();
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
            StartCoroutine(DelaySpeak("login"));
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private IEnumerator DelaySpeak(string ev)
        {
            yield return new WaitForSecondsRealtime(1.2f);
            Speak(ev);
        }

        private void OnSceneLoaded(Scene sc, LoadSceneMode mode)
        {
            if (sc.name.Contains("List") || sc.name.Contains("Select")) Speak("select");
            else if (sc.name.Contains("Game") && !sc.name.Contains("Result")) Speak("start");
            else if (sc.name.Contains("Result") && !sc.name.Contains("Total")) StartCoroutine(DelaySpeak("sss"));
        }

        private void InitPartners()
        {
            partners.Add(new PartnerLineData { id = "DERAKKUMA", name = "でらっくま", cv = "三森すずこ", login = "大変なことになっちゃったマ～イ！", select = "楽曲を選ぶマイ！", start = "準備が出来たら、トラックスタート！", clearS = "いけてるマイ！", clearSSS = "でらでらでら～っくす！神様降臨マーイ！", touch = "叩いちゃだめマーイ" });
            partners.Add(new PartnerLineData { id = "KANADERA", name = "カナデラ", cv = "結川あさき", login = "特別にカナデラと呼ぶことを許すぞ！", select = "遊ぶ曲、選べるかな？", start = "準備、できたかな？", clearS = "ふーん、なかなかやるみたいだね", clearSSS = "このスコア、王国中が驚くよ！王国一の腕前に違いない！", touch = "いたずらはお手の物だぞ！" });
            partners.Add(new PartnerLineData { id = "RAS", name = "ラズ", cv = "佐倉綾音", login = "カデコリーを選んでね！", select = "遊ぶ曲を選んでね！", start = "これでいいかな？", clearS = "わーい！すごいねー！かっこよかったよ！", clearSSS = "すっっごいよぉ！！神ワザすぎる～！", touch = "今日も元気にいってみよー！" });
            partners.Add(new PartnerLineData { id = "OTOHIME", name = "乙姫", cv = "浅川悠", login = "先客万来じゃー！！", select = "遊ぶ曲を選ぶのじゃ", start = "これで良いのかのう？", clearS = "ほっほう～なかなかやるのう～", clearSSS = "素敵！また舞い踊ってね！", touch = "いつもよりおおくまわっておるのじゃぁ～！！！！" });
            partners.Add(new PartnerLineData { id = "MILK", name = "みるく", cv = "伊藤あすか", login = "よく来たにゃ～！", select = "遊ぶ曲を選ぶにゃ！", start = "これでいいのかにゃ？", clearS = "早く遊ぶにゃ！早く遊ぶにゃ！！", clearSSS = "にゃにゃ！？すごすぎるにゃー！！", touch = "これでたっくさんおおっきくなるにゃー！" });
            partners.Add(new PartnerLineData { id = "SALT", name = "ソルト", cv = "五十嵐裕美", login = "うむ...頑張るです", select = "パン食べるです？", start = "いい匂い、するです。。。", clearS = "また来るのです！約束！", clearSSS = "……完璧。よくやったね", touch = "く...くすぐったいです...! にゃにゃ～ん ごろごろ～" });
            partners.Add(new PartnerLineData { id = "SHAMA", name = "しゃま", cv = "種﨑敦美", login = "あら、いらっしゃい", select = "私でいいのかしら？", start = "案内してあげるわね", clearS = "本当に嬉しいわ！ありがとう！", clearSSS = "お姉さん、本気にしちゃっていいのかしら？", touch = "うふ、だめよ？触っちゃ、だーめ！" });
            partners.Add(new PartnerLineData { id = "CHIFFON", name = "シフォン", cv = "MAKO", login = "ごきげんよう、準備はよろしいですか？", select = "どの楽曲をお選びになりますか？", start = "それでは、参りましょう！", clearS = "お見事です！", clearSSS = "完璧なハーモニーです！", touch = "こらこら、まだ食べちゃメッですよ？" });
            partners.Add(new PartnerLineData { id = "RIZ", name = "リズ (7sRef)", cv = "KALEIDXSCOPE制覇", login = "7sRefの世界へようこそ。私が案内するね", select = "どの記憶の扉を開こうか？", start = "私たちの旋律を響かせよう！", clearS = "素晴らしい輝きだね！", clearSSS = "これが私たちの紡いだ奇跡だね！", touch = "光と音の交差する場所で、また会えたね" });
        }
        public void Speak(string ev)
        {
            var p = partners.Find(x => x.id == currentPartnerId) ?? partners[0];
            string line = p.login;
            if (ev == "select") line = p.select;
            else if (ev == "start") line = p.start;
            else if (ev == "s") line = p.clearS;
            else if (ev == "sss") line = p.clearSSS;
            else if (ev == "touch") line = p.touch;

            if (nameText != null && lineText != null && subPanel != null)
            {
                nameText.text = $"◆ {p.name} (CV: {p.cv}) ◆";
                lineText.text = $"「{line}」";
                subPanel.SetActive(true);
                StopAllCoroutines();
                StartCoroutine(HideSubRoutine());
            }
            StartCoroutine(PlayLocalAudio(p.id, ev));
        }

        private IEnumerator HideSubRoutine()
        {
            yield return new WaitForSecondsRealtime(4.0f);
            if (subPanel != null) subPanel.SetActive(false);
        }

        private IEnumerator PlayLocalAudio(string id, string ev)
        {
            string dir = Path.Combine(Application.persistentDataPath, "PartnerVoices", id);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            foreach (var ext in new[] { ".wav", ".ogg", ".mp3" })
            {
                string file = Path.Combine(dir, ev + ext);
                if (File.Exists(file))
                {
                    AudioType aType = ext == ".ogg" ? AudioType.OGGVORBIS : (ext == ".mp3" ? AudioType.MPEG : AudioType.WAV);
                    using (var req = UnityWebRequestMultimedia.GetAudioClip("file://" + file, aType))
                    {
                        yield return req.SendWebRequest();
                        if (req.result == UnityWebRequest.Result.Success)
                        {
                            audioSrc.Stop();
                            audioSrc.clip = DownloadHandlerAudioClip.GetContent(req);
                            audioSrc.Play();
                        }
                    }
                    yield break;
                }
            }
        }

        private void BuildUI()
        {
            var cGo = new GameObject("PartnerVoiceCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10006;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();

            var openBtn = MakePanel(cGo.transform, new Vector2(380, -840), new Vector2(260, 95), new Color(0.85f, 0.35f, 0.6f, 0.94f));
            openBtn.AddComponent<Button>().onClick.AddListener(() => selectModal.SetActive(!selectModal.activeSelf));
            MakeText(openBtn.transform, "PARTNER\nセリフ/変更", Vector2.zero, 23, Color.white);

            subPanel = MakePanel(cGo.transform, new Vector2(0, -685), new Vector2(980, 155), new Color(0.08f, 0.08f, 0.14f, 0.94f));
            subPanel.AddComponent<Button>().onClick.AddListener(() => Speak("touch"));
            nameText = MakeText(subPanel.transform, "", new Vector2(0, 44), 23, Color.yellow);
            lineText = MakeText(subPanel.transform, "", new Vector2(0, -16), 27, Color.white);
            subPanel.SetActive(false);

            selectModal = MakePanel(cGo.transform, Vector2.zero, new Vector2(940, 1420), new Color(0.06f, 0.06f, 0.12f, 0.98f));
            MakeText(selectModal.transform, "◆ パートナー選択 (タップでボイス再生) ◆", new Vector2(0, 640), 34, Color.cyan);

            float y = 520f;
            foreach (var p in partners)
            {
                var item = p;
                var row = MakePanel(selectModal.transform, new Vector2(0, y), new Vector2(860, 95), new Color(0.2f, 0.25f, 0.4f, 0.95f));
                row.AddComponent<Button>().onClick.AddListener(() =>
                {
                    currentPartnerId = item.id;
                    PlayerPrefs.SetString("SelectedPartner", currentPartnerId);
                    PlayerPrefs.Save();
                    selectModal.SetActive(false);
                    Speak("login");
                });
                MakeText(row.transform, $"{item.name} <size=20>(CV: {item.cv})</size>", Vector2.zero, 27, Color.white);
                y -= 110f;
            }

            var closeBtn = MakePanel(selectModal.transform, new Vector2(0, -620), new Vector2(360, 75), Color.gray);
            closeBtn.AddComponent<Button>().onClick.AddListener(() => selectModal.SetActive(false));
            MakeText(closeBtn.transform, "閉じる", Vector2.zero, 26, Color.white);
            selectModal.SetActive(false);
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
            var r = g.AddComponent<RectTransform>(); r.anchoredPosition = pos; r.sizeDelta = new Vector2(900, 135);
            var tx = g.AddComponent<Text>();
            tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tx.text = t; tx.fontSize = sz; tx.alignment = TextAnchor.MiddleCenter; tx.color = col; return tx;
        }
    }
}
