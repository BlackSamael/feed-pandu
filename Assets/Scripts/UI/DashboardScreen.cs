using System;
using UnityEngine;
using UnityEngine.UI;

namespace FeedPandu.UI
{
    /// <summary>Parent view: who is signed in, the child's name, saved progress, Play.</summary>
    public class DashboardScreen
    {
        private readonly App app;
        private Text hello;
        private Text emailText;
        private Text lastPlayed;
        private Text saveStatus;
        private Text playLabel;
        private InputField childName;
        private Text stars;
        private Text rounds;
        private Text bananas;
        private Text sessions;

        public RectTransform Root { get; private set; }

        public DashboardScreen(App app)
        {
            this.app = app;
        }

        public void Build(Transform parent)
        {
            Root = UiKit.NewRect("DashboardScreen", parent);
            UiKit.Stretch(Root, 0f);

            Image card = UiKit.Panel(Root, "Card", UiKit.White, true);
            UiKit.Place(card.rectTransform, 80f, 200f, 920f, 1420f);

            Text brand = UiKit.Label(card.transform, "Brand", "Feed Pandu", 40, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(brand.rectTransform, 60f, 44f, 500f, 60f);

            Button logout = UiKit.TextButton(card.transform, "Logout", "Log out", new Color(0f, 0f, 0f, 0f), UiKit.Green, 32);
            UiKit.Place(logout.GetComponent<RectTransform>(), 660f, 40f, 200f, 70f);
            logout.onClick.AddListener(app.SignOut);

            hello = UiKit.Label(card.transform, "Hello", "Hello, parent", 62, UiKit.Ink, TextAnchor.MiddleLeft);
            UiKit.Place(hello.rectTransform, 60f, 120f, 800f, 84f);

            emailText = UiKit.Label(card.transform, "Email", "", 28, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(emailText.rectTransform, 60f, 210f, 800f, 44f);

            Text nameLabel = UiKit.Label(card.transform, "NameLabel", "Child's name", 30, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(nameLabel.rectTransform, 60f, 300f, 400f, 44f);
            childName = UiKit.TextInput(card.transform, "ChildName", "Add a name", false);
            UiKit.Place(childName.GetComponent<RectTransform>(), 60f, 348f, 800f, 104f);
            childName.onEndEdit.AddListener(OnNameChanged);

            stars = StatBox(card.transform, "Stars", 60f, 500f, "stars");
            rounds = StatBox(card.transform, "Rounds", 500f, 500f, "rounds played");
            bananas = StatBox(card.transform, "Bananas", 60f, 720f, "bananas fed");
            sessions = StatBox(card.transform, "Sessions", 500f, 720f, "sessions finished");

            lastPlayed = UiKit.Label(card.transform, "LastPlayed", "Not played yet.", 30, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(lastPlayed.rectTransform, 60f, 960f, 800f, 50f);
            saveStatus = UiKit.Label(card.transform, "SaveStatus", app.SaveStatus, 22, UiKit.InkSoft, TextAnchor.MiddleLeft);
            UiKit.Place(saveStatus.rectTransform, 60f, 1014f, 800f, 24f);

            Button play = UiKit.TextButton(card.transform, "Play", "Play", UiKit.Green, UiKit.White, 52);
            UiKit.Place(play.GetComponent<RectTransform>(), 60f, 1040f, 800f, 150f);
            playLabel = UiKit.ButtonLabel(play);
            play.onClick.AddListener(app.StartGame);

            Text hint = UiKit.Label(card.transform, "Hint", "5 rounds. Counts 1 to 5. Progress is saved as you go.", 28, UiKit.InkSoft, TextAnchor.MiddleCenter);
            UiKit.Place(hint.rectTransform, 60f, 1220f, 800f, 80f);

            Root.gameObject.SetActive(false);
        }

        private Text StatBox(Transform parent, string name, float x, float y, string caption)
        {
            Image box = UiKit.Panel(parent, name, new Color32(255, 250, 240, 255), true);
            UiKit.Place(box.rectTransform, x, y, 400f, 200f);
            Text value = UiKit.Label(box.transform, "Value", "0", 56, UiKit.Ink, TextAnchor.MiddleCenter);
            UiKit.Place(value.rectTransform, 0f, 34f, 400f, 80f);
            Text label = UiKit.Label(box.transform, "Caption", caption, 26, UiKit.InkSoft, TextAnchor.MiddleCenter);
            UiKit.Place(label.rectTransform, 0f, 118f, 400f, 50f);
            return value;
        }

        public void Show()
        {
            Root.gameObject.SetActive(true);
            Paint();
        }

        public void Hide()
        {
            Root.gameObject.SetActive(false);
        }

        private void Paint()
        {
            var p = app.Progress;
            emailText.text = app.Session != null ? app.Session.Email : "";
            hello.text = string.IsNullOrEmpty(p.child_name) ? "Hello, parent" : "Hello, " + p.child_name;
            if (childName.text != p.child_name) childName.text = p.child_name;
            stars.text = p.total_stars.ToString();
            rounds.text = p.rounds_completed.ToString();
            bananas.text = p.bananas_fed.ToString();
            sessions.text = p.sessions_completed.ToString();
            lastPlayed.text = DescribeLastPlayed(p.last_played_at);
            saveStatus.text = app.SaveStatus;
            playLabel.text = p.session_rounds_done > 0 ? "Keep playing" : "Play";
        }

        public void RefreshSaveStatus()
        {
            if (saveStatus != null) saveStatus.text = app.SaveStatus;
        }

        private void OnNameChanged(string value)
        {
            string trimmed = (value ?? "").Trim();
            if (trimmed.Length > 24) trimmed = trimmed.Substring(0, 24);
            app.Progress.child_name = trimmed;
            app.SaveProgress();
            Paint();
        }

        private static string DescribeLastPlayed(string iso)
        {
            if (string.IsNullOrEmpty(iso)) return "Not played yet.";
            DateTime when;
            if (!DateTime.TryParse(iso, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal, out when))
                return "Played before.";
            TimeSpan ago = DateTime.UtcNow - when;
            if (ago.TotalMinutes < 1) return "Played just now.";
            if (ago.TotalMinutes < 60) return "Played " + (int)ago.TotalMinutes + " min ago.";
            if (ago.TotalHours < 24) return "Played " + (int)ago.TotalHours + " hour" + ((int)ago.TotalHours == 1 ? "" : "s") + " ago.";
            return "Played " + (int)ago.TotalDays + " day" + ((int)ago.TotalDays == 1 ? "" : "s") + " ago.";
        }
    }
}
