using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Lumbre.Game.Editor
{
    internal static class AlphaOneArtBuilder
    {
        private const string Root = "Assets/Game/AlphaOne/Art/Generated";
        private const string TileRoot = Root + "/Tiles";
        private const string PropRoot = Root + "/Props";
        private const string ActorRoot = Root + "/Actors";

        public static void EnsureFolders()
        {
            EnsureFolder("Assets/Game/AlphaOne");
            EnsureFolder("Assets/Game/AlphaOne/Art");
            EnsureFolder(Root);
            EnsureFolder(TileRoot);
            EnsureFolder(PropRoot);
            EnsureFolder(ActorRoot);
        }

        public static TileBase GetTile(string palette)
        {
            EnsureFolders();
            var key = string.IsNullOrWhiteSpace(palette) ? "soil" : palette.ToLowerInvariant();
            var tilePath = TileRoot + "/tile-" + key + ".asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                tile.name = "Tile_" + key;
                AssetDatabase.CreateAsset(tile, tilePath);
            }

            tile.sprite = GetSprite("tile-" + key, CreateTileTexture(key), TileRoot);
            tile.colliderType = Tile.ColliderType.Grid;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        public static Sprite GetActorSprite(string kind, Color main, Color accent)
        {
            EnsureFolders();
            return GetSprite("actor-" + Sanitize(kind) + "-" + ColorKey(main),
                CreateActorTexture(kind, main, accent), ActorRoot, 48, 64);
        }

        public static Sprite GetPropSprite(string kind, Color main, Color accent)
        {
            EnsureFolders();
            return GetSprite("prop-" + Sanitize(kind) + "-" + ColorKey(main),
                CreatePropTexture(kind, main, accent), PropRoot, 64, 64);
        }

        private static Texture2D CreateTileTexture(string palette)
        {
            var texture = new Texture2D(64, 32, TextureFormat.RGBA32, false)
            {
                name = "TileTexture_" + palette,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var baseColor = Palette(palette);
            for (var y = 0; y < texture.height; y++)
            {
                for (var x = 0; x < texture.width; x++)
                {
                    var nx = Mathf.Abs(x - 31.5f) / 31.5f;
                    var ny = Mathf.Abs(y - 15.5f) / 15.5f;
                    if (nx + ny > 1f)
                    {
                        texture.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    var variation = ((x * 13 + y * 7 + palette.Length * 5) % 17) / 255f;
                    var color = new Color(
                        Mathf.Clamp01(baseColor.r + variation),
                        Mathf.Clamp01(baseColor.g + variation),
                        Mathf.Clamp01(baseColor.b + variation), 1f);
                    if (x == 31 || x == 32 || y == 15 || y == 16)
                    {
                        color = Color.Lerp(color, Color.white, 0.12f);
                    }

                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();
            return texture;
        }

        private static Texture2D CreateActorTexture(string kind, Color main, Color accent)
        {
            var texture = new Texture2D(48, 64, TextureFormat.RGBA32, false)
            {
                name = "ActorTexture_" + kind,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Clear(texture);
            var lower = kind.ToLowerInvariant();
            if (lower.Contains("enemy_") || lower.Contains("boss_"))
            {
                DrawCreature(texture, lower, main, accent);
            }
            else if (lower.Contains("npc-") || lower.Contains("guardian") || lower.Contains("ranger")
                || lower.Contains("arcanist") || lower.Contains("stalker"))
            {
                DrawCharacter(texture, lower, main, accent);
            }
            else
            {
                DrawCharacter(texture, lower, main, accent);
            }

            texture.Apply();
            return texture;
        }

        private static void DrawCharacter(Texture2D texture, string kind, Color main, Color accent)
        {
            var shadow = Color.Lerp(main, Color.black, 0.3f);
            var skin = Color.Lerp(accent, new Color(1f, 0.78f, 0.58f), 0.45f);
            FillEllipse(texture, 24, 50, 8, 9, skin);
            FillRect(texture, 16, 20, 16, 27, main);
            FillRect(texture, 16, 10, 7, 14, shadow);
            FillRect(texture, 25, 10, 7, 14, shadow);
            FillRect(texture, 19, 50, 4, 7, shadow);
            FillRect(texture, 26, 50, 4, 7, shadow);
            FillRect(texture, 20, 49, 3, 2, Color.black);
            FillRect(texture, 26, 49, 3, 2, Color.black);

            if (kind.Contains("guardian"))
            {
                FillRect(texture, 7, 24, 8, 15, new Color(0.72f, 0.76f, 0.82f));
                FillRect(texture, 36, 13, 3, 30, accent);
                FillRect(texture, 34, 10, 7, 5, accent);
            }
            else if (kind.Contains("ranger"))
            {
                FillRect(texture, 35, 22, 3, 25, new Color(0.48f, 0.28f, 0.12f));
                FillEllipse(texture, 34, 35, 9, 15, accent);
                FillRect(texture, 12, 40, 24, 3, accent);
            }
            else if (kind.Contains("arcanist"))
            {
                FillRect(texture, 35, 16, 3, 32, new Color(0.42f, 0.24f, 0.12f));
                FillDiamond(texture, 36, 13, 5, 7, new Color(0.5f, 0.9f, 1f));
                FillRect(texture, 11, 26, 26, 3, accent);
            }
            else if (kind.Contains("stalker"))
            {
                FillRect(texture, 12, 10, 24, 8, shadow);
                FillRect(texture, 8, 35, 8, 3, accent);
                FillRect(texture, 32, 35, 8, 3, accent);
            }
            else if (kind.Contains("npc-"))
            {
                var hash = Mathf.Abs(kind.GetHashCode());
                FillRect(texture, 13, 13, 22, 5, hash % 2 == 0 ? accent : shadow);
                if (hash % 3 == 0)
                {
                    FillRect(texture, 8, 29, 7, 4, accent);
                }
                else if (hash % 3 == 1)
                {
                    FillRect(texture, 34, 28, 7, 4, accent);
                }
            }
        }

        private static void DrawCreature(Texture2D texture, string kind, Color main, Color accent)
        {
            var boss = kind.Contains("boss_");
            var shadow = Color.Lerp(main, Color.black, 0.32f);
            if (kind.Contains("lobo") || kind.Contains("wolf"))
            {
                FillEllipse(texture, 24, 30, 18, 11, main);
                FillEllipse(texture, 35, 43, 8, 7, accent);
                FillDiamond(texture, 12, 43, 6, 12, shadow);
                FillDiamond(texture, 35, 50, 5, 10, shadow);
            }
            else if (kind.Contains("araña") || kind.Contains("spider"))
            {
                FillEllipse(texture, 24, 33, 11, 14, main);
                for (var leg = 0; leg < 4; leg++)
                {
                    FillRect(texture, 5 + leg * 5, 27 - leg, 15, 3, shadow);
                    FillRect(texture, 28 + leg * 3, 27 + leg, 15, 3, shadow);
                }
            }
            else if (kind.Contains("murciel") || kind.Contains("bat"))
            {
                FillEllipse(texture, 24, 33, 8, 8, main);
                FillDiamond(texture, 9, 32, 15, 14, accent);
                FillDiamond(texture, 39, 32, 15, 14, accent);
            }
            else if (kind.Contains("golem") || kind.Contains("titan"))
            {
                FillRect(texture, 12, 13, 24, 37, main);
                FillRect(texture, 7, 24, 8, 18, shadow);
                FillRect(texture, 33, 24, 8, 18, shadow);
                FillDiamond(texture, 24, 35, 6, 8, accent);
            }
            else if (kind.Contains("esqueleto") || kind.Contains("zombi") || kind.Contains("muertos"))
            {
                var bone = new Color(0.76f, 0.78f, 0.7f);
                FillRect(texture, 16, 19, 16, 29, main);
                FillEllipse(texture, 24, 50, 8, 8, bone);
                FillRect(texture, 19, 50, 3, 2, Color.black);
                FillRect(texture, 26, 50, 3, 2, Color.black);
                FillRect(texture, 36, 13, 3, 34, accent);
            }
            else if (kind.Contains("espirit") || kind.Contains("resonante"))
            {
                FillEllipse(texture, 24, 37, 13, 21, main);
                FillDiamond(texture, 24, 45, 8, 13, accent);
                FillRect(texture, 11, 15, 4, 23, accent);
                FillRect(texture, 33, 15, 4, 23, accent);
            }
            else if (kind.Contains("demon") || kind.Contains("caballero") || kind.Contains("rey_")
                || kind.Contains("soberano"))
            {
                FillRect(texture, 13, 17, 22, 32, main);
                FillDiamond(texture, 16, 54, 7, 10, shadow);
                FillDiamond(texture, 32, 54, 7, 10, shadow);
                FillDiamond(texture, 15, 58, 6, 14, accent);
                FillDiamond(texture, 33, 58, 6, 14, accent);
                FillRect(texture, 8, 13, 8, 3, accent);
                FillRect(texture, 32, 13, 8, 3, accent);
            }
            else
            {
                FillEllipse(texture, 24, 34, boss ? 16 : 11, boss ? 18 : 13, main);
                FillDiamond(texture, 24, 47, boss ? 10 : 7, boss ? 12 : 8, accent);
                FillRect(texture, 16, 51, 5, 8, shadow);
                FillRect(texture, 27, 51, 5, 8, shadow);
            }

            if (boss)
            {
                FillRect(texture, 7, 8, 34, 4, accent);
                FillRect(texture, 12, 4, 4, 8, accent);
                FillRect(texture, 32, 4, 4, 8, accent);
            }
        }

        private static Texture2D CreatePropTexture(string kind, Color main, Color accent)
        {
            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false)
            {
                name = "PropTexture_" + kind,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Clear(texture);
            var lower = kind.ToLowerInvariant();
            if (lower.Contains("tree") || lower.Contains("bush"))
            {
                FillRect(texture, 28, 3, 9, 32, new Color(0.28f, 0.15f, 0.08f));
                FillEllipse(texture, 32, 42, 21, 18, main);
                FillEllipse(texture, 18, 34, 13, 13, accent);
                FillEllipse(texture, 47, 35, 12, 12, accent);
            }
            else if (lower.Contains("crystal"))
            {
                FillDiamond(texture, 32, 34, 15, 29, main);
                FillDiamond(texture, 32, 38, 7, 22, accent);
            }
            else if (lower.Contains("lamp") || lower.Contains("torch"))
            {
                FillRect(texture, 29, 4, 6, 45, new Color(0.3f, 0.22f, 0.13f));
                FillEllipse(texture, 32, 52, 10, 10, accent);
                FillEllipse(texture, 32, 52, 5, 5, Color.white);
            }
            else if (lower.Contains("grave") || lower.Contains("rock") || lower.Contains("ruin"))
            {
                FillDiamond(texture, 32, 27, 23, 20, main);
                FillRect(texture, 17, 8, 30, 22, main);
                FillRect(texture, 23, 6, 18, 4, accent);
            }
            else
            {
                FillRect(texture, 13, 12, 38, 35, main);
                FillRect(texture, 18, 7, 28, 8, accent);
                FillRect(texture, 21, 22, 7, 7, Color.Lerp(accent, Color.black, 0.35f));
                FillRect(texture, 36, 22, 7, 7, Color.Lerp(accent, Color.black, 0.35f));
            }

            texture.Apply();
            return texture;
        }

        private static Sprite GetSprite(string name, Texture2D texture, string folder, int width = 64,
            int height = 32)
        {
            var texturePath = folder + "/" + name + ".png";
            var bytes = texture.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(texture);
            // Generated art is authoritative. Rewriting the small procedural texture on each
            // build keeps palette/shape changes reproducible instead of leaving stale PNG data.
            File.WriteAllBytes(texturePath, bytes);

            AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 64f;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        }

        private static void Clear(Texture2D texture)
        {
            var clear = new Color[texture.width * texture.height];
            for (var index = 0; index < clear.Length; index++)
            {
                clear[index] = Color.clear;
            }

            texture.SetPixels(clear);
        }

        private static void FillRect(Texture2D texture, int startX, int startY, int width, int height,
            Color color)
        {
            for (var y = startY; y < startY + height; y++)
            {
                for (var x = startX; x < startX + width; x++)
                {
                    if (x >= 0 && x < texture.width && y >= 0 && y < texture.height)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void FillEllipse(Texture2D texture, int centerX, int centerY, int radiusX,
            int radiusY, Color color)
        {
            for (var y = centerY - radiusY; y <= centerY + radiusY; y++)
            {
                for (var x = centerX - radiusX; x <= centerX + radiusX; x++)
                {
                    var nx = (x - centerX) / (float)Mathf.Max(1, radiusX);
                    var ny = (y - centerY) / (float)Mathf.Max(1, radiusY);
                    if (nx * nx + ny * ny <= 1f && x >= 0 && y >= 0 && x < texture.width && y < texture.height)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void FillDiamond(Texture2D texture, int centerX, int centerY, int radiusX,
            int radiusY, Color color)
        {
            for (var y = centerY - radiusY; y <= centerY + radiusY; y++)
            {
                for (var x = centerX - radiusX; x <= centerX + radiusX; x++)
                {
                    var nx = Mathf.Abs(x - centerX) / (float)Mathf.Max(1, radiusX);
                    var ny = Mathf.Abs(y - centerY) / (float)Mathf.Max(1, radiusY);
                    if (nx + ny <= 1f && x >= 0 && y >= 0 && x < texture.width && y < texture.height)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static Color Palette(string key)
        {
            switch (key)
            {
                case "stone": return new Color(0.28f, 0.32f, 0.36f);
                case "grass": return new Color(0.18f, 0.42f, 0.23f);
                case "path": return new Color(0.55f, 0.38f, 0.2f);
                case "dirt": return new Color(0.45f, 0.27f, 0.16f);
                case "swamp": return new Color(0.2f, 0.31f, 0.22f);
                case "water": return new Color(0.1f, 0.36f, 0.55f);
                case "wood": return new Color(0.43f, 0.24f, 0.12f);
                case "mine": return new Color(0.22f, 0.23f, 0.27f);
                case "cave": return new Color(0.13f, 0.15f, 0.2f);
                case "graveyard": return new Color(0.22f, 0.2f, 0.27f);
                case "crystal": return new Color(0.16f, 0.47f, 0.62f);
                case "fortress": return new Color(0.25f, 0.2f, 0.23f);
                default: return new Color(0.36f, 0.28f, 0.2f);
            }
        }

        private static string ColorKey(Color color)
        {
            return Mathf.RoundToInt(color.r * 9f).ToString()
                + Mathf.RoundToInt(color.g * 9f)
                + Mathf.RoundToInt(color.b * 9f);
        }

        private static string Sanitize(string value)
        {
            var result = string.IsNullOrWhiteSpace(value) ? "asset" : value.ToLowerInvariant();
            foreach (var character in Path.GetInvalidFileNameChars())
            {
                result = result.Replace(character.ToString(), string.Empty);
            }

            return result.Replace(' ', '-');
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var slash = path.LastIndexOf('/');
            var parent = path.Substring(0, slash);
            var folder = path.Substring(slash + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
