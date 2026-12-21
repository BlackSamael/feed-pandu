using UnityEngine;

namespace FeedPandu.UI
{
    /// <summary>
    /// Every picture in the game is drawn here, in code, into a Color32 buffer.
    /// No image files, so the WebGL build stays small and there is nothing to
    /// import. Coordinates are pixels with y pointing up (Unity texture order).
    /// </summary>
    public static class Art
    {
        public static readonly Color32 BananaFill = new Color32(255, 211, 78, 255);
        public static readonly Color32 BananaEdge = new Color32(191, 132, 0, 255);
        public static readonly Color32 StarFill = new Color32(245, 179, 1, 255);
        public static readonly Color32 StarEdge = new Color32(201, 143, 0, 255);

        private const int Samples = 4;

        // --------------------------------------------------------------- shapes

        /// <summary>Smile-shaped banana, tips up, three-pixel outline.</summary>
        public static void DrawBanana(Color32[] px, int w, int h)
        {
            float cx = 0.5f * w;
            float cy = 0.78f * h;
            float radius = 0.40f * h;
            float halfThickness = 0.15f * h;
            float a0 = 214f * Mathf.Deg2Rad;
            float a1 = 326f * Mathf.Deg2Rad;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float d = BananaDistance(x + 0.5f, y + 0.5f, cx, cy, radius, halfThickness, a0, a1);
                    float cover = Mathf.Clamp01(0.5f - d);
                    if (cover <= 0f) continue;
                    float inner = Mathf.Clamp01(0.5f - (d + 3f));
                    px[y * w + x] = Blend(px[y * w + x], Blend(BananaEdge, BananaFill, inner), cover);
                }
            }
            DrawStem(px, w, h, cx, cy, radius, a0);
        }

        private static float BananaDistance(float x, float y, float cx, float cy, float radius, float halfThickness, float a0, float a1)
        {
            float dx = x - cx;
            float dy = y - cy;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            float ang = Mathf.Atan2(dy, dx);
            while (ang < a0) ang += 2f * Mathf.PI;
            if (ang >= a0 && ang <= a1)
            {
                return Mathf.Abs(len - radius) - halfThickness;
            }
            float endAngle = (ang - a0) < (a1 - ang) ? a0 : a1;
            float ex = cx + radius * Mathf.Cos(endAngle);
            float ey = cy + radius * Mathf.Sin(endAngle);
            float ddx = x - ex;
            float ddy = y - ey;
            return Mathf.Sqrt(ddx * ddx + ddy * ddy) - halfThickness;
        }

        private static void DrawStem(Color32[] px, int w, int h, float cx, float cy, float radius, float a0)
        {
            float ex = cx + radius * Mathf.Cos(a0);
            float ey = cy + radius * Mathf.Sin(a0);
            float stemRadius = 0.05f * h;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f) - ex;
                    float dy = (y + 0.5f) - ey;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) - stemRadius;
                    float cover = Mathf.Clamp01(0.5f - d);
                    if (cover <= 0f) continue;
                    px[y * w + x] = Blend(px[y * w + x], new Color32(122, 90, 26, 255), cover);
                }
            }
        }

        /// <summary>Five-pointed star with a thin outline.</summary>
        public static void DrawStar(Color32[] px, int w, int h)
        {
            float cx = 0.5f * w;
            float cy = 0.5f * h;
            float outer = 0.47f * Mathf.Min(w, h);
            float inner = outer * 0.42f;
            Vector2[] poly = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0) ? outer : inner;
                poly[i] = new Vector2(cx + r * Mathf.Cos(ang), cy + r * Mathf.Sin(ang));
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < Samples; sy++)
                    {
                        for (int sx = 0; sx < Samples; sx++)
                        {
                            float fx = x + (sx + 0.5f) / Samples;
                            float fy = y + (sy + 0.5f) / Samples;
                            if (InsidePolygon(poly, fx, fy)) hits++;
                        }
                    }
                    if (hits == 0) continue;
                    float cover = hits / (float)(Samples * Samples);
                    int innerHits = 0;
                    float shrink = 3.2f;
                    for (int sy = 0; sy < Samples; sy++)
                    {
                        for (int sx = 0; sx < Samples; sx++)
                        {
                            float fx = x + (sx + 0.5f) / Samples;
                            float fy = y + (sy + 0.5f) / Samples;
                            float dx = fx - cx;
                            float dy = fy - cy;
                            float scale = Mathf.Max(0.001f, 1f - shrink / Mathf.Max(1f, Mathf.Sqrt(dx * dx + dy * dy)));
                            if (InsidePolygon(poly, cx + dx * scale, cy + dy * scale)) innerHits++;
                        }
                    }
                    float innerCover = innerHits / (float)(Samples * Samples);
                    px[y * w + x] = Blend(px[y * w + x], Blend(StarEdge, StarFill, innerCover), cover);
                }
            }
        }

        /// <summary>Filled disc, used for the panda's head, ears, eyes and nose.</summary>
        public static void DrawDisc(Color32[] px, int w, int h, Color32 fill)
        {
            float cx = 0.5f * w;
            float cy = 0.5f * h;
            float r = 0.5f * Mathf.Min(w, h) - 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f) - cx;
                    float dy = (y + 0.5f) - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) - r;
                    float cover = Mathf.Clamp01(0.5f - d);
                    if (cover <= 0f) continue;
                    px[y * w + x] = Blend(px[y * w + x], fill, cover);
                }
            }
        }

        /// <summary>Rounded rectangle used for panels and buttons (9-sliced in Unity).</summary>
        public static void DrawRoundedBox(Color32[] px, int w, int h, int radius, Color32 fill)
        {
            float halfW = 0.5f * w - 0.5f;
            float halfH = 0.5f * h - 0.5f;
            float r = Mathf.Min(radius, Mathf.Min(halfW, halfH));
            float cx = 0.5f * w;
            float cy = 0.5f * h;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float qx = Mathf.Abs((x + 0.5f) - cx) - (halfW - r);
                    float qy = Mathf.Abs((y + 0.5f) - cy) - (halfH - r);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float d = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
                    float cover = Mathf.Clamp01(0.5f - d);
                    if (cover <= 0f) continue;
                    px[y * w + x] = Blend(px[y * w + x], fill, cover);
                }
            }
        }

        // -------------------------------------------------------------- helpers

        private static bool InsidePolygon(Vector2[] poly, float x, float y)
        {
            bool inside = false;
            int n = poly.Length;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                bool crosses = ((poly[i].y > y) != (poly[j].y > y)) &&
                               (x < (poly[j].x - poly[i].x) * (y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x);
                if (crosses) inside = !inside;
            }
            return inside;
        }

        private static Color32 Blend(Color32 dst, Color32 src, float amount)
        {
            if (amount <= 0f) return dst;
            float a = Mathf.Clamp01(amount) * (src.a / 255f);
            float da = dst.a / 255f;
            float outA = a + da * (1f - a);
            if (outA <= 0f) return new Color32(0, 0, 0, 0);
            float r = (src.r * a + dst.r * da * (1f - a)) / outA;
            float g = (src.g * a + dst.g * da * (1f - a)) / outA;
            float b = (src.b * a + dst.b * da * (1f - a)) / outA;
            return new Color32((byte)Mathf.Clamp(r, 0, 255), (byte)Mathf.Clamp(g, 0, 255), (byte)Mathf.Clamp(b, 0, 255), (byte)Mathf.Clamp(outA * 255f, 0, 255));
        }
    }
}
