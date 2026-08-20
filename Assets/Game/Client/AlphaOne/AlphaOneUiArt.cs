using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    /// <summary>
    /// Small runtime-generated presentation art for the Alpha. It is intentionally
    /// non-persistent: UI textures are recreated with the canvas and never serialized
    /// into a scene or save file.
    /// </summary>
    internal static class AlphaOneUiArt
    {
        public static Sprite CreateBackdrop()
        {
            var texture = CreateTexture(512, 256, "AlphaOne_Backdrop");
            for (var y = 0; y < texture.height; y++)
            {
                var t = y / (float)(texture.height - 1);
                var sky = Color.Lerp(new Color(0.025f, 0.075f, 0.14f),
                    new Color(0.24f, 0.46f, 0.58f), t);
                for (var x = 0; x < texture.width; x++)
                {
                    texture.SetPixel(x, y, sky);
                }
            }

            FillCircle(texture, 390, 190, 30, new Color(1f, 0.78f, 0.36f, 0.8f));
            FillTriangle(texture, 0, 86, 155, 190, 290, 86, new Color(0.035f, 0.12f, 0.16f));
            FillTriangle(texture, 180, 72, 330, 190, 512, 72, new Color(0.025f, 0.09f, 0.13f));
            for (var x = 14; x < texture.width; x += 31)
            {
                var height = 2 + (x * 7) % 8;
                FillRect(texture, x, 198 - height, 4, height, new Color(0.95f, 0.72f, 0.3f, 0.7f));
            }

            FillRect(texture, 0, 190, texture.width, 66, new Color(0.025f, 0.06f, 0.08f));
            FillRect(texture, 60, 155, 84, 44, new Color(0.08f, 0.16f, 0.18f));
            FillRect(texture, 78, 137, 49, 62, new Color(0.1f, 0.19f, 0.21f));
            FillTriangle(texture, 55, 155, 102, 126, 149, 155, new Color(0.16f, 0.25f, 0.24f));
            FillRect(texture, 84, 163, 9, 13, new Color(1f, 0.58f, 0.2f));
            FillRect(texture, 113, 163, 9, 13, new Color(1f, 0.58f, 0.2f));
            FillRect(texture, 238, 166, 6, 28, new Color(0.26f, 0.14f, 0.08f));
            FillCircle(texture, 241, 161, 14, new Color(1f, 0.35f, 0.12f, 0.95f));
            FillCircle(texture, 241, 161, 6, new Color(1f, 0.9f, 0.43f));
            FillRect(texture, 326, 148, 10, 46, new Color(0.24f, 0.12f, 0.08f));
            FillDiamond(texture, 331, 135, 18, 27, new Color(0.3f, 0.86f, 0.92f, 0.82f));
            texture.Apply();
            return CreateSprite(texture, "AlphaOne_Backdrop");
        }

        public static Sprite CreateCharacter(string classId, Color main, Color accent)
        {
            var texture = CreateTexture(96, 128, "Preview_" + classId);
            var shadow = Color.Lerp(main, Color.black, 0.35f);
            var skin = new Color(1f, 0.72f, 0.52f);
            FillEllipse(texture, 48, 93, 18, 22, skin);
            FillRect(texture, 27, 40, 42, 48, main);
            FillRect(texture, 29, 22, 16, 27, shadow);
            FillRect(texture, 51, 22, 16, 27, shadow);
            FillRect(texture, 35, 91, 10, 17, shadow);
            FillRect(texture, 51, 91, 10, 17, shadow);

            var lower = (classId ?? string.Empty).ToLowerInvariant();
            if (lower.Contains("guardian"))
            {
                FillRect(texture, 8, 45, 20, 35, new Color(0.72f, 0.78f, 0.84f));
                FillRect(texture, 73, 24, 7, 74, accent);
                FillRect(texture, 66, 18, 20, 11, accent);
            }
            else if (lower.Contains("ranger"))
            {
                FillRect(texture, 74, 34, 6, 66, new Color(0.48f, 0.28f, 0.12f));
                FillEllipse(texture, 74, 66, 20, 32, accent);
                FillRect(texture, 21, 64, 54, 6, accent);
            }
            else if (lower.Contains("arcanist"))
            {
                FillRect(texture, 75, 24, 6, 76, new Color(0.42f, 0.24f, 0.12f));
                FillDiamond(texture, 78, 18, 11, 15, new Color(0.46f, 0.93f, 1f));
                FillRect(texture, 20, 46, 56, 7, accent);
            }
            else
            {
                FillRect(texture, 21, 27, 54, 18, shadow);
                FillRect(texture, 10, 62, 23, 7, accent);
                FillRect(texture, 63, 62, 23, 7, accent);
            }

            texture.Apply();
            return CreateSprite(texture, "Preview_" + classId);
        }

        public static Sprite CreateIcon(string kind, Color color)
        {
            var texture = CreateTexture(64, 64, "Icon_" + kind);
            var accent = Color.Lerp(color, Color.white, 0.35f);
            FillCircle(texture, 32, 32, 28, new Color(0.03f, 0.08f, 0.12f, 0.88f));
            var lower = (kind ?? string.Empty).ToLowerInvariant();
            if (lower.Contains("sword") || lower.Contains("attack"))
            {
                FillRect(texture, 28, 12, 8, 38, accent);
                FillRect(texture, 17, 28, 30, 7, accent);
                FillRect(texture, 24, 44, 16, 6, color);
            }
            else if (lower.Contains("shield") || lower.Contains("defense"))
            {
                FillDiamond(texture, 32, 33, 19, 24, accent);
                FillDiamond(texture, 32, 34, 11, 16, color);
            }
            else if (lower.Contains("area") || lower.Contains("aoe"))
            {
                FillCircle(texture, 32, 32, 21, color);
                FillCircle(texture, 32, 32, 11, new Color(0.03f, 0.08f, 0.12f));
                FillCircle(texture, 32, 32, 4, accent);
            }
            else if (lower.Contains("map"))
            {
                FillRect(texture, 13, 15, 38, 34, color);
                FillRect(texture, 18, 20, 8, 24, accent);
                FillRect(texture, 28, 20, 8, 24, Color.Lerp(color, Color.black, 0.25f));
                FillRect(texture, 38, 20, 8, 24, accent);
            }
            else if (lower.Contains("pause"))
            {
                FillRect(texture, 22, 16, 7, 32, accent);
                FillRect(texture, 36, 16, 7, 32, accent);
            }
            else
            {
                FillRect(texture, 17, 19, 30, 27, color);
                FillRect(texture, 22, 13, 20, 9, accent);
                FillRect(texture, 24, 27, 6, 6, accent);
                FillRect(texture, 35, 27, 6, 6, accent);
            }

            texture.Apply();
            return CreateSprite(texture, "Icon_" + kind);
        }

        private static Texture2D CreateTexture(int width, int height, string name)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
        }

        private static Sprite CreateSprite(Texture2D texture, string name)
        {
            var sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 64f);
            sprite.name = name;
            return sprite;
        }

        private static void FillRect(Texture2D texture, int x, int y, int width, int height, Color color)
        {
            for (var py = y; py < y + height; py++)
            {
                for (var px = x; px < x + width; px++)
                {
                    if (px >= 0 && py >= 0 && px < texture.width && py < texture.height)
                    {
                        texture.SetPixel(px, py, color);
                    }
                }
            }
        }

        private static void FillCircle(Texture2D texture, int cx, int cy, int rx, Color color)
        {
            for (var y = cy - rx; y <= cy + rx; y++)
            {
                for (var x = cx - rx; x <= cx + rx; x++)
                {
                    var dx = (x - cx) / (float)Mathf.Max(1, rx);
                    var dy = (y - cy) / (float)Mathf.Max(1, rx);
                    if (dx * dx + dy * dy <= 1f && x >= 0 && y >= 0 && x < texture.width && y < texture.height)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void FillEllipse(Texture2D texture, int cx, int cy, int rx, int ry, Color color)
        {
            for (var y = cy - ry; y <= cy + ry; y++)
            {
                for (var x = cx - rx; x <= cx + rx; x++)
                {
                    var dx = (x - cx) / (float)Mathf.Max(1, rx);
                    var dy = (y - cy) / (float)Mathf.Max(1, ry);
                    if (dx * dx + dy * dy <= 1f && x >= 0 && y >= 0 && x < texture.width && y < texture.height)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void FillDiamond(Texture2D texture, int cx, int cy, int rx, int ry, Color color)
        {
            for (var y = cy - ry; y <= cy + ry; y++)
            {
                for (var x = cx - rx; x <= cx + rx; x++)
                {
                    var dx = Mathf.Abs(x - cx) / (float)Mathf.Max(1, rx);
                    var dy = Mathf.Abs(y - cy) / (float)Mathf.Max(1, ry);
                    if (dx + dy <= 1f && x >= 0 && y >= 0 && x < texture.width && y < texture.height)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void FillTriangle(Texture2D texture, int x0, int y0, int x1, int y1, int x2, int y2,
            Color color)
        {
            var minX = Mathf.Max(0, Mathf.Min(x0, Mathf.Min(x1, x2)));
            var maxX = Mathf.Min(texture.width - 1, Mathf.Max(x0, Mathf.Max(x1, x2)));
            var minY = Mathf.Max(0, Mathf.Min(y0, Mathf.Min(y1, y2)));
            var maxY = Mathf.Min(texture.height - 1, Mathf.Max(y0, Mathf.Max(y1, y2)));
            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    var a = (x1 - x0) * (y - y0) - (y1 - y0) * (x - x0);
                    var b = (x2 - x1) * (y - y1) - (y2 - y1) * (x - x1);
                    var c = (x0 - x2) * (y - y2) - (y0 - y2) * (x - x2);
                    if ((a >= 0f && b >= 0f && c >= 0f) || (a <= 0f && b <= 0f && c <= 0f))
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }
    }
}
