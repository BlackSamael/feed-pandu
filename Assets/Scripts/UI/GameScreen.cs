using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FeedPandu.Core;

namespace FeedPandu.UI
{
    /// <summary>
    /// The playable part. Pandu asks for a number; the child puts that many
    /// bananas on the plate and presses Feed Pandu. All art is code-drawn.
    /// </summary>
    public class GameScreen
    {
        private readonly App app;
        private readonly GameRules rules = new GameRules();
        private readonly List<Button> tray = new List<Button>();
        private readonly List<Image> targetDots = new List<Image>();

        private RectTransform pandaRoot;
        private RectTransform mouth;
        private RectTransform plate;
        private Text prompt;
        private Text roundChip;
        private Text starChip;
        private Text plateLabel;
        private Text plateWantsLabel;
        private Text feedback;
        private Button feed;
        private Text feedLabel;
        private Button undo;
        private Image celebrationStar;
        private Coroutine celebrationStarRoutine;
        private bool locked;

        public RectTransform Root { get; private set; }

        public GameScreen(App app)
        {
            this.app = app;
        }

        public void Build(Transform parent)
        {
            Root = UiKit.NewRect("GameScreen", parent);
            UiKit.Stretch(Root, 0f);

            Button back = UiKit.TextButton(Root, "Back", "< Parents", new Color(0f, 0f, 0f, 0f), UiKit.Green, 32);
            UiKit.Place(back.GetComponent<RectTransform>(), 20f, 40f, 230f, 80f);
            back.onClick.AddListener(app.BackToDashboard);

            Image chip = UiKit.Panel(Root, "RoundChip", UiKit.White, true);
            UiKit.Place(chip.rectTransform, 340f, 40f, 400f, 80f);
            roundChip = UiKit.Label(chip.transform, "Text", "Round 1 of 5", 30, UiKit.InkSoft, TextAnchor.MiddleCenter);
            UiKit.Stretch(roundChip.rectTransform, 4f);

            Image starChipBg = UiKit.Panel(Root, "StarChip", UiKit.White, true);
            UiKit.Place(starChipBg.rectTransform, 820f, 40f, 220f, 80f);
            Image starIcon = UiKit.Icon(starChipBg.transform, "StarIcon", ArtSprites.Star, Color.white);
            UiKit.Place(starIcon.rectTransform, 26f, 20f, 40f, 40f);
            starChip = UiKit.Label(starChipBg.transform, "Count", "0", 34, UiKit.Ink, TextAnchor.MiddleLeft);
            UiKit.Place(starChip.rectTransform, 80f, 0f, 120f, 80f);

            Image bubble = UiKit.Panel(Root, "Bubble", UiKit.White, true);
            UiKit.Place(bubble.rectTransform, 60f, 150f, 960f, 150f);
            prompt = UiKit.Label(bubble.transform, "Prompt", "Feed Pandu 3 bananas!", 46, UiKit.Ink, TextAnchor.MiddleCenter);
            UiKit.Place(prompt.rectTransform, 12f, 8f, 936f, 76f);
            for (int i = 0; i < GameRules.TargetMax; i++)
            {
                Image dot = UiKit.Icon(bubble.transform, "TargetDot" + i, ArtSprites.Disc, UiKit.Green);
                targetDots.Add(dot);
            }

            BuildPanda();

            celebrationStar = UiKit.Icon(Root, "CelebrationStar", ArtSprites.Star, UiKit.Yellow);
            UiKit.Place(celebrationStar.rectTransform, 475f, 710f, 130f, 130f);
            celebrationStar.gameObject.SetActive(false);

            Image plateBg = UiKit.Panel(Root, "Plate", new Color32(255, 253, 245, 255), true);
            UiKit.Place(plateBg.rectTransform, 60f, 850f, 960f, 150f);
            plate = plateBg.rectTransform;

            plateLabel = UiKit.Label(Root, "PlateLabel", "0 on the plate", 34, UiKit.Ink, TextAnchor.MiddleCenter);
            UiKit.Place(plateLabel.rectTransform, 60f, 1002f, 960f, 38f);
            plateWantsLabel = UiKit.Label(Root, "PlateWantsLabel", "Pandu wants 3", 24, UiKit.InkSoft, TextAnchor.MiddleCenter);
            UiKit.Place(plateWantsLabel.rectTransform, 60f, 1040f, 960f, 28f);

            undo = UiKit.TextButton(Root, "Undo", "Take one back", new Color(0f, 0f, 0f, 0f), UiKit.InkSoft, 28);
            UiKit.Place(undo.GetComponent<RectTransform>(), 740f, 1068f, 300f, 56f);
            undo.onClick.AddListener(OnUndo);

            BuildTray();

            feed = UiKit.TextButton(Root, "Feed", "Feed Pandu", UiKit.Green, UiKit.White, 48);
            UiKit.Place(feed.GetComponent<RectTransform>(), 60f, 1470f, 960f, 150f);
            feedLabel = UiKit.ButtonLabel(feed);
            feed.onClick.AddListener(OnFeed);

            feedback = UiKit.Label(Root, "Feedback", "", 36, UiKit.Green, TextAnchor.MiddleCenter);
            UiKit.Place(feedback.rectTransform, 60f, 1650f, 960f, 160f);

            Root.gameObject.SetActive(false);
        }

        private void BuildPanda()
        {
            pandaRoot = UiKit.NewRect("Panda", Root);
            UiKit.Place(pandaRoot, 280f, 320f, 520f, 500f);

            Image earL = UiKit.Icon(pandaRoot, "EarL", ArtSprites.Disc, new Color32(43, 43, 43, 255));
            UiKit.Place(earL.rectTransform, 20f, 0f, 150f, 150f);
            Image earR = UiKit.Icon(pandaRoot, "EarR", ArtSprites.Disc, new Color32(43, 43, 43, 255));
            UiKit.Place(earR.rectTransform, 350f, 0f, 150f, 150f);

            Image head = UiKit.Icon(pandaRoot, "Head", ArtSprites.Disc, UiKit.White);
            UiKit.Place(head.rectTransform, 45f, 60f, 430f, 430f);

            Image patchL = UiKit.Icon(pandaRoot, "PatchL", ArtSprites.Disc, new Color32(43, 43, 43, 255));
            UiKit.Place(patchL.rectTransform, 110f, 170f, 120f, 145f);
            Image patchR = UiKit.Icon(pandaRoot, "PatchR", ArtSprites.Disc, new Color32(43, 43, 43, 255));
            UiKit.Place(patchR.rectTransform, 290f, 170f, 120f, 145f);

            Image pupilL = UiKit.Icon(pandaRoot, "PupilL", ArtSprites.Disc, UiKit.White);
            UiKit.Place(pupilL.rectTransform, 148f, 208f, 46f, 46f);
            Image pupilR = UiKit.Icon(pandaRoot, "PupilR", ArtSprites.Disc, UiKit.White);
            UiKit.Place(pupilR.rectTransform, 328f, 208f, 46f, 46f);

            Image cheekL = UiKit.Icon(pandaRoot, "CheekL", ArtSprites.Disc, new Color32(255, 179, 179, 150));
            UiKit.Place(cheekL.rectTransform, 70f, 300f, 80f, 80f);
            Image cheekR = UiKit.Icon(pandaRoot, "CheekR", ArtSprites.Disc, new Color32(255, 179, 179, 150));
            UiKit.Place(cheekR.rectTransform, 370f, 300f, 80f, 80f);

            Image nose = UiKit.Icon(pandaRoot, "Nose", ArtSprites.Disc, new Color32(43, 43, 43, 255));
            UiKit.Place(nose.rectTransform, 225f, 300f, 70f, 52f);

            Image mouthBg = UiKit.Panel(pandaRoot, "Mouth", new Color32(43, 43, 43, 255), true);
            UiKit.Place(mouthBg.rectTransform, 205f, 368f, 110f, 22f);
            mouth = mouthBg.rectTransform;
        }

        private void BuildTray()
        {
            for (int i = 0; i < GameRules.BananasInTray; i++)
            {
                int column = i % 3;
                int row = i / 3;
                Button button = UiKit.IconButton(Root, "Banana" + i, ArtSprites.Banana, Color.white);
                button.GetComponent<Image>().color = new Color32(255, 251, 233, 255);
                UiKit.Place(button.GetComponent<RectTransform>(), 60f + column * 330f, 1140f + row * 160f, 300f, 140f);
                int captured = i;
                button.onClick.AddListener(delegate { OnBananaTap(captured); });
                tray.Add(button);
            }
        }

        // ------------------------------------------------------------- session

        public void StartSession(int resumeAtRound)
        {
            Root.gameObject.SetActive(true);
            StopAllAnimations();
            rules.StartSession(new System.Random(), resumeAtRound);
            locked = false;
            RenderRound();
        }

        public void Hide()
        {
            StopAllAnimations();
            Root.gameObject.SetActive(false);
        }

        private void StopAllAnimations()
        {
            app.StopCoroutine("RoundTransition");
            if (pandaRoot != null) pandaRoot.localScale = Vector3.one;
            if (celebrationStarRoutine != null)
            {
                app.StopCoroutine(celebrationStarRoutine);
                celebrationStarRoutine = null;
            }
            if (celebrationStar != null)
            {
                celebrationStar.color = UiKit.Yellow;
                celebrationStar.rectTransform.localScale = Vector3.one;
                celebrationStar.gameObject.SetActive(false);
            }
        }

        private void RenderRound()
        {
            int target = rules.Target;
            roundChip.text = "Round " + rules.RoundNumber + " of " + GameRules.RoundsPerSession;
            starChip.text = rules.Stars.ToString();
            prompt.text = "Feed Pandu " + target + " banana" + (target == 1 ? "" : "s") + "!";
            PaintTargetDots(target);
            feedback.text = "";
            feedback.color = UiKit.InkSoft;
            PaintPlate();
            PaintTray();
        }

        private void PaintPlate()
        {
            for (int i = plate.childCount - 1; i >= 0; i--) Object.Destroy(plate.GetChild(i).gameObject);
            int shown = Mathf.Min(rules.OnPlate, GameRules.BananasInTray);
            float width = 120f;
            float startX = (960f - shown * width) * 0.5f;
            for (int i = 0; i < shown; i++)
            {
                Image icon = UiKit.Icon(plate, "PlateBanana" + i, ArtSprites.Banana, Color.white);
                UiKit.Place(icon.rectTransform, startX + i * width, 8f, 130f, 130f);
            }
            plateLabel.text = rules.OnPlate + " on the plate";
            plateWantsLabel.text = "Pandu wants " + rules.Target;
            feed.interactable = rules.OnPlate > 0 && !locked;
            feedLabel.text = locked ? "..." : "Feed Pandu";
            undo.gameObject.SetActive(rules.OnPlate > 0 && !locked);
        }

        private void PaintTargetDots(int target)
        {
            float dotSize = 28f;
            float dotGap = 14f;
            float rowWidth = target * dotSize + (target - 1) * dotGap;
            float startX = (960f - rowWidth) * 0.5f;

            for (int i = 0; i < targetDots.Count; i++)
            {
                bool shown = i < target;
                targetDots[i].gameObject.SetActive(shown);
                if (shown)
                {
                    UiKit.Place(targetDots[i].rectTransform, startX + i * (dotSize + dotGap), 96f, dotSize, dotSize);
                }
            }
        }

        private void PaintTray()
        {
            int used = Mathf.Min(rules.OnPlate, tray.Count);
            for (int i = 0; i < tray.Count; i++)
            {
                bool gone = i < used;
                tray[i].interactable = !gone && !locked;
                Image img = tray[i].GetComponent<Image>();
                img.color = gone ? new Color32(245, 240, 230, 255) : new Color32(255, 251, 233, 255);
                Image icon = tray[i].GetComponentInChildren<Image>();
                if (icon != null && icon != img) icon.color = gone ? new Color(1f, 1f, 1f, 0.25f) : Color.white;
            }
        }

        // -------------------------------------------------------------- input

        private void OnBananaTap(int index)
        {
            if (locked) return;
            if (!rules.AddBanana()) return;
            feedback.text = "";
            PaintPlate();
            PaintTray();
            Punch(pandaRoot, 0.97f, 0.12f);
        }

        private void OnUndo()
        {
            if (locked) return;
            if (!rules.RemoveBanana()) return;
            PaintPlate();
            PaintTray();
        }

        private void OnFeed()
        {
            if (locked || rules.OnPlate == 0) return;
            int target = rules.Target;
            FeedResult result = rules.Commit();

            if (result == FeedResult.Correct)
            {
                locked = true;
                starChip.text = rules.Stars.ToString();
                feedback.text = "Yes! That's " + target + " banana" + (target == 1 ? "" : "s") + ".";
                feedback.color = UiKit.Green;
                celebrationStarRoutine = app.StartCoroutine(CelebrationStarRoutine());
                PaintPlate();
                PaintTray();
                app.OnRoundDone(rules.Stars, rules.BananasFed, rules.RoundNumber);
                app.StartCoroutine(RoundTransition(1.3f, false));
                return;
            }

            if (result == FeedResult.TooMany)
            {
                locked = true;
                feedback.text = "That's too many! Pandu asked for " + target + ". Let's try again.";
                feedback.color = UiKit.Red;
                PaintPlate();
                PaintTray();
                Shake(pandaRoot);
                app.StartCoroutine(RoundTransition(1.7f, true));
                return;
            }

            feedback.text = "Not yet. Pandu wants " + target + ", you have " + rules.OnPlate + ".";
            feedback.color = UiKit.Red;
        }

        private IEnumerator CelebrationStarRoutine()
        {
            celebrationStar.gameObject.SetActive(true);
            RectTransform starRect = celebrationStar.rectTransform;
            starRect.localScale = Vector3.zero;

            float elapsed = 0f;
            const float popDuration = 0.18f;
            while (elapsed < popDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / popDuration);
                float scale = Mathf.Lerp(0f, 1.12f, Mathf.SmoothStep(0f, 1f, t));
                starRect.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            starRect.localScale = Vector3.one;

            yield return new WaitForSecondsRealtime(0.45f);

            elapsed = 0f;
            const float fadeDuration = 0.25f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                Color color = celebrationStar.color;
                color.a = 1f - Mathf.Clamp01(elapsed / fadeDuration);
                celebrationStar.color = color;
                yield return null;
            }

            celebrationStar.gameObject.SetActive(false);
            celebrationStar.color = UiKit.Yellow;
            celebrationStarRoutine = null;
        }

        private IEnumerator RoundTransition(float delay, bool resetPlate)
        {
            yield return new WaitForSeconds(delay);
            if (resetPlate)
            {
                rules.ClearPlate();
                locked = false;
                feedback.text = "";
                PaintPlate();
                PaintTray();
                yield break;
            }
            bool finished = rules.AdvanceRound();
            if (finished)
            {
                app.OnSessionDone(rules.Stars, rules.BananasFed);
                yield break;
            }
            locked = false;
            RenderRound();
        }

        private void Punch(RectTransform target, float scale, float seconds)
        {
            if (target == null) return;
            app.StartCoroutine(PunchRoutine(target, scale, seconds));
        }

        private IEnumerator PunchRoutine(RectTransform target, float scale, float seconds)
        {
            Vector3 from = Vector3.one;
            Vector3 to = new Vector3(scale, scale, 1f);
            float t = 0f;
            while (t < seconds)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(t / seconds) * Mathf.PI);
                target.localScale = Vector3.Lerp(from, to, k);
                yield return null;
            }
            target.localScale = from;
        }

        private void Shake(RectTransform target)
        {
            if (target != null) app.StartCoroutine(ShakeRoutine(target));
        }

        private IEnumerator ShakeRoutine(RectTransform target)
        {
            Vector2 basePos = target.anchoredPosition;
            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                float offset = Mathf.Sin(t * 40f) * 10f * (1f - t / 0.4f);
                target.anchoredPosition = new Vector2(basePos.x + offset, basePos.y);
                yield return null;
            }
            target.anchoredPosition = basePos;
        }
    }
}
