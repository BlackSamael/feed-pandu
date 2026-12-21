using System;
using UnityEngine;

namespace FeedPandu.UI
{
    /// <summary>Turns the code-drawn shapes in Art.cs into Unity sprites, once.</summary>
    public static class ArtSprites
    {
        private static Sprite banana;
        private static Sprite star;
        private static Sprite disc;
        private static Sprite whiteBox;
        private static Sprite greenBox;

        public static Sprite Banana
        {
            get
            {
                if (banana == null) banana = Make(256, 0, Art.DrawBanana);
                return banana;
            }
        }

        public static Sprite Star
        {
            get
            {
                if (star == null) star = Make(256, 0, Art.DrawStar);
                return star;
            }
        }

        public static Sprite Disc
        {
            get
            {
                if (disc == null) disc = Make(128, 0, delegate(Color32[] px, int w, int h) { Art.DrawDisc(px, w, h, new Color32(255, 255, 255, 255)); });
                return disc;
            }
        }

        /// <summary>White rounded box, 9-sliced so it stretches without stretching the corners.</summary>
        public static Sprite WhiteBox
        {
            get
            {
                if (whiteBox == null) whiteBox = Make(96, 26, delegate(Color32[] px, int w, int h) { Art.DrawRoundedBox(px, w, h, 26, new Color32(255, 255, 255, 255)); });
                return whiteBox;
            }
        }

        private static Sprite Make(int size, int border, Action<Color32[], int, int> draw)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[size * size];
            draw(px, size, size);
            tex.SetPixels32(px);
            tex.Apply();
            Vector4 border4 = new Vector4(border, border, border, border);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border4);
        }
    }
}
