using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MajdataPlay.CustomModes
{
    [Serializable]
    public class ArcadeFriendProfile
    {
        public string friendId;
        public string playerName;
        public int deluxeRating;
        public string courseBadge;
        public float baseAchievement; // ライバル基準達成率
        public string favoriteSong;
        public bool isRival;          // 最大3人までtrue
        public bool isInMultiParty;   // マルチプレイ同行中フラグ
    }

    [Serializable]
    public class FriendSystemSaveData
    {
        public List<ArcadeFriendProfile> friends = new List<ArcadeFriendProfile>();
    }

    public class ArcadeFriendAndRivalSystem : MonoBehaviour
    {
        public static ArcadeFriendAndRivalSystem Instance { get; private set; }
        public FriendSystemSaveData data = new FriendSystemSaveData();

        // 選曲制限時間（通常・マルチは99秒 / フリーダムモードは10分=600秒）
        public float selectRemainingSeconds = 99f;
        private bool isInSongSelectScene = false;
        private float idleSeconds = 0f;
        private bool friendPickedThisTurn = false;

        // UI要素
        private GameObject timerBadgePanel;
        private Text timerText;
        private GameObject rivalComparePanel; // 公式準拠：選曲画面右上のライバル達成率一覧
        private Text rivalCompareText;
        private GameObject multiPartyBanner;
        private Text multiPartyBannerText;
        private GameObject friendModal;
        private Transform friendListContainer;

        private string SavePath => Path.Combine(Application.persistentDataPath, "arcade_friends_rivals.json");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("ArcadeFriendAndRivalSystem");
            DontDestroyOnLoad(go);
            go.AddComponent<ArcadeFriendAndRivalSystem>();
        }

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
            InitDefaultFriendsIfEmpty();
            BuildUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void InitDefaultFriendsIfEmpty()
        {
            if (data.friends != null && data.friends.Count > 0) return;
            data.friends = new List<ArcadeFriendProfile>
            {
                new ArcadeFriendProfile { friendId = "F01", playerName = "ＫＡＮＡＤＥ", deluxeRating = 15840, courseBadge = "真皆伝", baseAchievement = 100.8920f, favoriteSong = "Xaleid◆scopiX", isRival = true, isInMultiParty = true },
                new ArcadeFriendProfile { friendId = "F02", playerName = "ＲＡＳ★７７", deluxeRating = 14920, courseBadge = "十段", baseAchievement = 100.4150f, favoriteSong = "居並ぶ穀物と溜息まじりの運送屋", isRival = true, isInMultiParty = false },
                new ArcadeFriendProfile { friendId = "F03", playerName = "ＳＡＬＴ＿Ｐ", deluxeRating = 13650, courseBadge = "八段", baseAchievement = 99.7800f, favoriteSong = "系ぎて", isRival = true, isInMultiParty = false },
                new ArcadeFriendProfile { friendId = "F04", playerName = "ＭＩＬＫにゃ", deluxeRating = 12100, courseBadge = "五段", baseAchievement = 98.9500f, favoriteSong = "Paradisoda", isRival = false, isInMultiParty = false },
                new ArcadeFriendProfile { friendId = "F05", playerName = "ＯＴＯＨＩＭＥ", deluxeRating = 15210, courseBadge = "真十段", baseAchievement = 100.6200f, favoriteSong = "AFTER PANDORA", isRival = false, isInMultiParty = false },
                new ArcadeFriendProfile { friendId = "F06", playerName = "ＤＥＲＡＫＵＭＡ", deluxeRating = 10500, courseBadge = "初段", baseAchievement = 97.4500f, favoriteSong = "果ての空、僕らが見た光。", isRival = false, isInMultiParty = false }
            };
            SaveData();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            string sName = scene.name;
            isInSongSelectScene = sName.Contains("List") || sName.Contains("Select");
            idleSeconds = 0f;
            friendPickedThisTurn = false;

            var mgr = ArcadeModeManager.Instance;
            bool isFreedom = (mgr != null && mgr.currentMode == CustomGameMode.Freedom);

            // フリーダムモードは1人プレイ専用のため、マルチ同行を自動解除
            if (isFreedom && ArcadeShopAndMultiSystem.Instance != null)
            {
                ArcadeShopAndMultiSystem.Instance.isMultiPlayActive = false;
            }

            if (isInSongSelectScene)
            {
                selectRemainingSeconds = isFreedom ? 600f : 99f;
            }
        }

        private void Update()
        {
            var mgr = ArcadeModeManager.Instance;
            bool isFreedom = (mgr != null && mgr.currentMode == CustomGameMode.Freedom);

            // 1. 選曲タイマー更新（通常・マルチは99秒 / フリーダムは10分=600秒）
            if (timerBadgePanel != null)
            {
                timerBadgePanel.SetActive(isInSongSelectScene);
                if (isInSongSelectScene)
                {
                    if (isFreedom)
                    {
                        float fSec = mgr.freedomRemainingSeconds;
                        int m = Mathf.FloorToInt(fSec / 60f);
                        int s = Mathf.FloorToInt(fSec % 60f);
                        timerText.text = $"FREEDOM TIME\n{m:00}:{s:00}";
                    }
                    else
                    {
                        if (selectRemainingSeconds > 0f)
                        {
                            selectRemainingSeconds = Mathf.Max(0f, selectRemainingSeconds - Time.deltaTime);
                        }
                        timerText.text = $"TIME\n{Mathf.CeilToInt(selectRemainingSeconds):00}";
                    }
                }
            }

            // 2. 公式準拠：選曲画面右上のライバル達成率一覧（最大3人）表示更新
            if (rivalComparePanel != null)
            {
                rivalComparePanel.SetActive(isInSongSelectScene);
                if (isInSongSelectScene)
                {
                    UpdateRivalComparisonOverlay();
                }
            }

            // 3. マルチプレイ中の同行フレンド表示＆非操作時のフレンド自動選曲演出
            bool isMulti = !isFreedom && ArcadeShopAndMultiSystem.Instance != null && ArcadeShopAndMultiSystem.Instance.isMultiPlayActive;
            var partyFriends = data.friends.Where(f => f.isInMultiParty).ToList();

            if (multiPartyBanner != null)
            {
                multiPartyBanner.SetActive(isMulti && partyFriends.Count > 0);
                if (isMulti && partyFriends.Count > 0)
                {
                    string names = string.Join(" / ", partyFriends.Select(f => $"{f.playerName}(★{f.deluxeRating})"));
                    multiPartyBannerText.text = $"【MULTI PLAY 同行中】2P～: {names}\n※5秒間操作しないとフレンドが楽曲を選びます！";
                }
            }

            if (isInSongSelectScene && isMulti && partyFriends.Count > 0 && !friendPickedThisTurn)
            {
                if (Input.touchCount > 0 || Input.GetMouseButtonDown(0))
                {
                    idleSeconds = 0f;
                }
                else
                {
                    idleSeconds += Time.deltaTime;
                    if (idleSeconds >= 5.0f)
                    {
                        friendPickedThisTurn = true;
                        var picker = partyFriends[UnityEngine.Random.Range(0, partyFriends.Count)];
                        TriggerFriendAutoSongSelect(picker);
                    }
                }
            }
        }

        private void TriggerFriendAutoSongSelect(ArcadeFriendProfile picker)
        {
            if (ArcadeModeUIController.Instance != null)
            {
                ArcadeModeUIController.Instance.ShowDramaticBanner(
                    $"★ フレンド選曲：{picker.playerName} ★",
                    $"あなたが操作していないため、同行フレンドの {picker.playerName} が\nお気に入り楽曲『{picker.favoriteSong}』をリクエスト選曲しました！",
                    new Color(0.1f, 0.35f, 0.55f, 0.96f),
                    3.2f
                );
            }
        }

        private void UpdateRivalComparisonOverlay()
        {
            var rivals = data.friends.Where(f => f.isRival).Take(3).ToList();
            if (rivals.Count == 0)
            {
                rivalCompareText.text = "【ライバル達成率一覧】\n未登録（最大3人まで登録可）";
                return;
            }

            float myBest = 100.1200f;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("◆ RIVAL SCORE (最大3人) ◆");
            sb.AppendLine($"YOU : {myBest:F4}%");
            foreach (var r in rivals)
            {
                float diff = myBest - r.baseAchievement;
                string sign = diff >= 0 ? "+" : "";
                string rankTag = r.baseAchievement >= 100.5f ? "SSS+" : (r.baseAchievement >= 100.0f ? "SSS" : "SS+");
                sb.AppendLine($"{r.playerName}: {r.baseAchievement:F4}% [{rankTag}] ({sign}{diff:F4}%)");
            }
            rivalCompareText.text = sb.ToString();
        }

        // ==========================================
        // フレンド・ライバル管理UI構築
        // ==========================================
        private void BuildUI()
        {
            var cGo = new GameObject("FriendRivalCanvas");
            cGo.transform.SetParent(transform);
            var cv = cGo.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 10002;
            var sc = cGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1080, 1920);
            cGo.AddComponent<GraphicRaycaster>();
