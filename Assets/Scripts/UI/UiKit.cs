using UnityEngine;
using UnityEngine.UI;

namespace FeedPandu.UI
{
    /// <summary>
    /// Small helpers that build uGUI elements from code, so the project needs no
    /// prefabs, no scene wiring and no imported assets. Layout uses a fixed
    /// 1080 x 1920 reference canvas and absolute positions from the top-left.
    /// </summary>
    public static class UiKit
    {
        public static readonly Color Ink = new Color32(36, 31, 26, 255);
        public static readonly Color InkSoft = new Color32(109, 97, 87, 255);
        public static readonly Color Green = new Color32(47, 125, 79, 255);
        public static readonly Color GreenDark = new Color32(36, 96, 61, 255);
        public static readonly Color Cream = new Color32(255, 246, 226, 255);
        public static readonly Color White = new Color32(255, 255, 255, 255);
        public static readonly Color Yellow = new Color32(255, 211, 78, 255);
        public static readonly Color Red = new Color32(179, 38, 30, 255);
        public static readonly Color Line = new Color32(239, 230, 216, 255);
        public static readonly Color Amber = new Color32(255, 241, 201, 255);

        public const float RefWidth = 1080f;
        public const float RefHeight = 1920f;

        private static Font cachedFont;

        public static Font Font
        {
            get
            {
                if (cachedFont != null) return cachedFont;
                try
                {
                    cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                catch (System.Exception)
                {
                    cachedFont = null;
                }
                if (cachedFont == null)
                {
                    try
                    {
                        cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                    }
                    catch (System.Exception)
                    {
                        cachedFont = null;
                    }
                }
                if (cachedFont == null) cachedFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
                return cachedFont;
            }
        }

        public static RectTransform NewRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>Places a rect from the top-left corner of its parent, in reference pixels.</summary>
        public static void Place(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = new Vector2(x, -y);
        }

        public static void Stretch(RectTransform rt, float inset)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        public static Image Panel(Transform parent, string name, Color color, bool rounded)
        {
            RectTransform rt = NewRect(name, parent);
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (rounded)
            {
                img.sprite = ArtSprites.WhiteBox;
                img.type = Image.Type.Sliced;
            }
            return img;
        }

        public static Image Icon(Transform parent, string name, Sprite sprite, Color color)
        {
            RectTransform rt = NewRect(name, parent);
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.preserveAspect = true;
            return img;
        }

        public static Text Label(Transform parent, string name, string text, int size, Color color, TextAnchor anchor)
        {
            RectTransform rt = NewRect(name, parent);
            Text label = rt.gameObject.AddComponent<Text>();
            label.font = Font;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = anchor;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.supportRichText = false;
            return label;
        }

        public static Button TextButton(Transform parent, string name, string caption, Color background, Color textColor, int fontSize)
        {
            Image bg = Panel(parent, name, background, true);
            Button button = bg.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.94f, 0.94f, 0.94f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
            colors.fadeDuration = 0.05f;
            button.colors = colors;
            button.targetGraphic = bg;

            Text label = Label(bg.transform, "Label", caption, fontSize, textColor, TextAnchor.MiddleCenter);
            Stretch(label.rectTransform, 8f);
            label.verticalOverflow = VerticalWrapMode.Truncate;
            return button;
        }

        public static Text ButtonLabel(Button button)
        {
            return button.GetComponentInChildren<Text>();
        }

        public static InputField TextInput(Transform parent, string name, string placeholder, bool password)
        {
            Image bg = Panel(parent, name, new Color32(255, 253, 248, 255), true);
            InputField field = bg.gameObject.AddComponent<InputField>();

            Text text = Label(bg.transform, "Text", "", 36, Ink, TextAnchor.MiddleLeft);
            Stretch(text.rectTransform, 24f);
            text.supportRichText = false;

            Text hint = Label(bg.transform, "Placeholder", placeholder, 36, new Color32(150, 140, 128, 255), TextAnchor.MiddleLeft);
            Stretch(hint.rectTransform, 24f);
            hint.supportRichText = false;

            field.textComponent = text;
            field.placeholder = hint;
            field.targetGraphic = bg;
            field.lineType = InputField.LineType.SingleLine;
            field.characterLimit = password ? 64 : 48;
            if (password)
            {
                field.contentType = InputField.ContentType.Password;
                field.asteriskChar = '*';
            }
            else
            {
                field.contentType = InputField.ContentType.Standard;
            }
            field.transition = Selectable.Transition.None;
            return field;
        }

        public static Button IconButton(Transform parent, string name, Sprite sprite, Color tint)
        {
            Image bg = Panel(parent, name, new Color32(255, 255, 255, 255), true);
            Button button = bg.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            Image icon = Icon(bg.transform, "Icon", sprite, tint);
            Stretch(icon.rectTransform, 22f);
            return button;
        }
    }
}
