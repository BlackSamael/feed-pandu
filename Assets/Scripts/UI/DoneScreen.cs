using UnityEngine;
using UnityEngine.UI;

namespace FeedPandu.UI
{
    /// <summary>End of a five-round session.</summary>
    public class DoneScreen
    {
        private readonly App app;
        private Text title;
        private Text line;
        private Text stars;
        private Text bananas;

        public RectTransform Root { get; private set; }

        public DoneScreen(App app)
        {
            this.app = app;
        }

        public void Build(Transform parent)
        {
            Root = UiKit.NewRect("DoneScreen", parent);
            UiKit.Stretch(Root, 0f);

            Image card = UiKit.Panel(Root, "Card", UiKit.White, true);
            UiKit.Place(card.rectTransform, 80f, 380f, 920f, 1000f);

            Image starIcon = UiKit.Icon(card.transform, "StarIcon", ArtSprites.Star, Color.white);
            UiKit.Place(starIcon.rectTransform, 410f, 70f, 100f, 100f);

            title = UiKit.Label(card.transform, "Title", "Great job!", 62, UiKit.Ink, TextAnchor.MiddleCenter);
            UiKit.Place(title.rectTransform, 60f, 200f, 800f, 90f);

            line = UiKit.Label(card.transform, "Line", "", 34, UiKit.InkSoft, TextAnchor.UpperCenter);
            UiKit.Place(line.rectTransform, 60f, 300f, 800f, 120f);

            stars = StatBox(card.transform, "Stars", 60f, 450f, "stars this session");
            bananas = StatBox(card.transform, "Bananas", 500f, 450f, "bananas fed");

            Text replayNote = UiKit.Label(card.transform, "ReplayNote", "Play again any time - Pandu keeps your stars.", 26, UiKit.InkSoft, TextAnchor.MiddleCenter);
            UiKit.Place(replayNote.rectTransform, 60f, 685f, 800f, 55f);

            Button back = UiKit.TextButton(card.transform, "Back", "Back to parents", UiKit.Green, UiKit.White, 44);
            UiKit.Place(back.GetComponent<RectTransform>(), 60f, 760f, 800f, 140f);
            back.onClick.AddListener(app.BackToDashboard);

            Root.gameObject.SetActive(false);
        }

        private Text StatBox(Transform parent, string name, float x, float y, string caption)
        {
            Image box = UiKit.Panel(parent, name, new Color32(255, 250, 240, 255), true);
            UiKit.Place(box.rectTransform, x, y, 400f, 220f);
            Text value = UiKit.Label(box.transform, "Value", "0", 60, UiKit.Ink, TextAnchor.MiddleCenter);
            UiKit.Place(value.rectTransform, 0f, 30f, 400f, 90f);
            Text label = UiKit.Label(box.transform, "Caption", caption, 26, UiKit.InkSoft, TextAnchor.MiddleCenter);
            UiKit.Place(label.rectTransform, 0f, 130f, 400f, 60f);
            return value;
        }

        public void Show(string childName, int starsEarned, int bananasFed)
        {
            Root.gameObject.SetActive(true);
            title.text = string.IsNullOrEmpty(childName) ? "Great job!" : "Great job, " + childName + "!";
            line.text = "Pandu ate " + bananasFed + " bananas and you earned " + starsEarned + " stars.";
            stars.text = starsEarned.ToString();
            bananas.text = bananasFed.ToString();
        }

        public void Hide()
        {
            Root.gameObject.SetActive(false);
        }
    }
}
