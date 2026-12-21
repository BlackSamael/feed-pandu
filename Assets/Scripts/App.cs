using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FeedPandu.Backend;
using FeedPandu.Core;
using FeedPandu.UI;

namespace FeedPandu
{
    /// <summary>
    /// Owns the app: builds the canvas and the four screens from code, holds the
    /// signed-in parent and the child's progress, and moves between screens.
    /// There is nothing to wire in the scene: Boot() runs on load.
    /// </summary>
    public class App : MonoBehaviour
    {
        public IBackend Backend { get; private set; }
        public AuthSession Session { get; private set; }
        public ProgressData Progress { get; private set; }
        public string SaveStatus { get; private set; } = "Saved just now";

        private LoginScreen login;
        private DashboardScreen dashboard;
        private GameScreen game;
        private DoneScreen done;

        private int baseStars;
        private int baseBananas;
        private int baseRounds;
        private int baseSessions;
        private int sessionRoundOffset;
        private int saveVersion;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (FindObjectOfType<App>() != null) return;
            GameObject go = new GameObject("Feed Pandu");
            go.AddComponent<App>();
        }

        private void Awake()
        {
            Progress = new ProgressData();
            Backend = BackendConfig.IsConfigured
                ? (IBackend)new SupabaseBackend(BackendConfig.SupabaseUrl, BackendConfig.SupabaseAnonKey)
                : new LocalBackend();
            BuildCanvas();
        }

        private void BuildCanvas()
        {
            if (Camera.main == null)
            {
                GameObject cameraGo = new GameObject("Main Camera", typeof(Camera));
                Camera camera = cameraGo.GetComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = UiKit.Cream;
                camera.orthographic = true;
                cameraGo.tag = "MainCamera";
            }

            GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(UiKit.RefWidth, UiKit.RefHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            Image background = UiKit.Panel(canvas.transform, "Background", UiKit.Cream, false);
            UiKit.Stretch(background.rectTransform, 0f);
            background.raycastTarget = false;

            if (!Backend.IsLive)
            {
                Image banner = UiKit.Panel(canvas.transform, "ModeBanner", UiKit.Amber, false);
                UiKit.Place(banner.rectTransform, 0f, 0f, UiKit.RefWidth, 130f);
                Text bannerText = UiKit.Label(banner.transform, "Text",
                    "LOCAL MODE - no Supabase keys yet, so login and progress stay on this device. See docs/SETUP.md.",
                    26, new Color32(90, 67, 0, 255), TextAnchor.MiddleCenter);
                UiKit.Stretch(bannerText.rectTransform, 16f);
            }

            login = new LoginScreen(this);
            login.Build(canvas.transform);

            dashboard = new DashboardScreen(this);
            dashboard.Build(canvas.transform);

            game = new GameScreen(this);
            game.Build(canvas.transform);

            done = new DoneScreen(this);
            done.Build(canvas.transform);

            ShowLogin();
        }

        // ------------------------------------------------------------- screens

        private void ShowLogin()
        {
            dashboard.Hide();
            game.Hide();
            done.Hide();
            login.Show();
        }

        public void OnSignedIn(AuthSession session)
        {
            Session = session;
            Progress = new ProgressData();
            Progress.user_id = session.UserId;
            StartCoroutine(LoadThenDashboard(session));
        }

        private IEnumerator LoadThenDashboard(AuthSession session)
        {
            yield return StartCoroutine(Backend.LoadProgress(session.UserId, session.AccessToken,
                delegate(ProgressData loaded)
                {
                    Progress = loaded ?? new ProgressData();
                    Progress.user_id = session.UserId;
                },
                delegate(string message)
                {
                    Debug.LogWarning("Could not load progress: " + message);
                    Progress = new ProgressData();
                    Progress.user_id = session.UserId;
                }));
            login.Hide();
            dashboard.Show();
        }

        public void SignOut()
        {
            Session = null;
            Progress = new ProgressData();
            ShowLogin();
        }

        public void StartGame()
        {
            baseStars = Progress.total_stars;
            baseBananas = Progress.bananas_fed;
            baseRounds = Progress.rounds_completed;
            baseSessions = Progress.sessions_completed;
            sessionRoundOffset = Mathf.Clamp(Progress.session_rounds_done, 0, GameRules.RoundsPerSession - 1);

            login.Hide();
            dashboard.Hide();
            done.Hide();
            game.StartSession(sessionRoundOffset);
        }

        public void BackToDashboard()
        {
            game.Hide();
            done.Hide();
            dashboard.Show();
        }

        public void OnRoundDone(int starsThisSession, int bananasThisSession, int roundsDone)
        {
            Progress.total_stars = baseStars + starsThisSession;
            Progress.bananas_fed = baseBananas + bananasThisSession;
            Progress.rounds_completed = baseRounds + Mathf.Max(0, roundsDone - sessionRoundOffset);
            Progress.session_rounds_done = Mathf.Min(roundsDone, GameRules.RoundsPerSession);
            SaveProgress();
        }

        public void OnSessionDone(int starsThisSession, int bananasThisSession)
        {
            Progress.total_stars = baseStars + starsThisSession;
            Progress.bananas_fed = baseBananas + bananasThisSession;
            Progress.rounds_completed = baseRounds + GameRules.RoundsPerSession - sessionRoundOffset;
            Progress.sessions_completed = baseSessions + 1;
            Progress.session_rounds_done = 0;
            SaveProgress();
            game.Hide();
            done.Show(Progress.child_name, starsThisSession, bananasThisSession);
        }

        public void SaveProgress()
        {
            Progress.last_played_at = ProgressData.Now();
            if (Session == null) return;

            int currentSaveVersion = ++saveVersion;
            SetSaveStatus("Saving...");
            StartCoroutine(SaveProgressWithRetry(Progress.Clone(), Session.AccessToken, currentSaveVersion));
        }

        private IEnumerator SaveProgressWithRetry(ProgressData data, string accessToken, int currentSaveVersion)
        {
            bool succeeded = false;
            string message = "";
            yield return StartCoroutine(Backend.SaveProgress(data, accessToken,
                delegate { succeeded = true; },
                delegate(string error) { message = error; }));

            if (succeeded)
            {
                if (currentSaveVersion == saveVersion) SetSaveStatus("Saved just now");
                yield break;
            }

            Debug.LogWarning("Could not save progress: " + message);
            if (currentSaveVersion == saveVersion) SetSaveStatus("Not saved - will retry");
            yield return new WaitForSecondsRealtime(3f);

            if (currentSaveVersion == saveVersion) SetSaveStatus("Saving...");
            succeeded = false;
            message = "";
            yield return StartCoroutine(Backend.SaveProgress(data, accessToken,
                delegate { succeeded = true; },
                delegate(string error) { message = error; }));

            if (succeeded)
            {
                if (currentSaveVersion == saveVersion) SetSaveStatus("Saved just now");
            }
            else
            {
                Debug.LogWarning("Could not save progress after retry: " + message);
                if (currentSaveVersion == saveVersion) SetSaveStatus("Not saved - will retry");
            }
        }

        private void SetSaveStatus(string status)
        {
            SaveStatus = status;
            if (dashboard != null) dashboard.RefreshSaveStatus();
        }
    }
}
