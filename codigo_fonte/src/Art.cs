using System;
using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    // Pixel art gerada a partir de texto. Cada caractere é um pixel; '.' é transparente.
    public static class PixelArt
    {
        public const float PixelsPerUnit = 16f;

        public static Color32 Hex(string h)
        {
            Color c; ColorUtility.TryParseHtmlString(h, out c); return c;
        }

        public static string[] Concat(string[] a, string[] b)
        {
            var r = new string[a.Length + b.Length];
            a.CopyTo(r, 0); b.CopyTo(r, a.Length);
            return r;
        }

        public static Sprite Build(string[] rows, Dictionary<char, Color32> pal)
        {
            int h = rows.Length, w = 0;
            foreach (var r in rows) w = Math.Max(w, r.Length);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                string row = rows[y];
                for (int x = 0; x < w; x++)
                {
                    char ch = x < row.Length ? row[x] : '.';
                    Color32 c;
                    px[(h - 1 - y) * w + x] = pal.TryGetValue(ch, out c) ? c : new Color32(0, 0, 0, 0);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), PixelsPerUnit);
        }

    // (classe SpriteSet abaixo)
        // Carrega da pasta sprites/:
        //   <id>_idle1.png, <id>_idle2.png...  e  <id>_run1.png, <id>_run2.png...  (quantos quadros houver)
        //   ou <id>_idle.png / <id>.png como quadro único.
        // Retorna null se não houver arquivo: aí o mod usa a pixel art embutida.
        public static SpriteSet LoadSet(string id)
        {
            string dir = UmaCompanionsPlugin.SpriteDir;
            if (dir == null || !System.IO.Directory.Exists(dir)) return null;
            var idle = LoadSeq(dir, id + "_idle");
            if (idle.Count == 0)
            {
                var one = LoadPng(System.IO.Path.Combine(dir, id + "_idle.png")) ?? LoadPng(System.IO.Path.Combine(dir, id + ".png"));
                if (one == null) return null;
                idle.Add(one);
            }
            var run = LoadSeq(dir, id + "_run");
            if (run.Count == 0) run.AddRange(idle);
            return new SpriteSet { Idle = idle.ToArray(), Run = run.ToArray() };
        }

        private static List<Sprite> LoadSeq(string dir, string baseName)
        {
            var list = new List<Sprite>();
            for (int i = 1; i <= 32; i++)
            {
                var sp = LoadPng(System.IO.Path.Combine(dir, baseName + i + ".png"));
                if (sp == null) break;
                list.Add(sp);
            }
            return list;
        }

        private static Sprite LoadPng(string path)
        {
            try
            {
                if (!System.IO.File.Exists(path)) return null;
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!ImageConversion.LoadImage(tex, System.IO.File.ReadAllBytes(path))) return null;
                // imagens pequenas são pixel art: mantém nítido
                tex.filterMode = tex.height <= 160 ? FilterMode.Point : FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                float ppu = tex.height / Mathf.Max(0.3f, UmaCompanionsPlugin.Instance.SpriteHeight.Value);
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), ppu);
            }
            catch (Exception e)
            {
                UmaCompanionsPlugin.Log.LogWarning("Falha ao carregar " + path + ": " + e.Message);
                return null;
            }
        }

        // Camada 8 = Terrain no Hollow Knight
        public const int TerrainMask = 1 << 8;

        // Chão logo abaixo de origin. Se origin já está dentro do terreno (degrau, parede),
        // não há chão válido: o raio atravessaria e acharia um piso mais baixo.
        public static bool FindGround(Vector2 origin, float dist, out float y)
        {
            y = 0f;
            if (Physics2D.OverlapPoint(origin, TerrainMask) != null) return false;
            var hit = Physics2D.Raycast(origin, Vector2.down, dist, TerrainMask);
            y = hit.collider != null ? hit.point.y : 0f;
            return hit.collider != null;
        }

        public static bool Blocked(Vector2 a, Vector2 b)
        {
            return Physics2D.Linecast(a, b, 1 << 8).collider != null;
        }
    }

    public class SpriteSet
    {
        public Sprite[] Idle, Run;

        public Sprite Frame(bool running, float time, float idleFps = 5f, float runFps = 12f)
        {
            var seq = running ? Run : Idle;
            int i = (int)(time * (running ? runFps : idleFps)) % seq.Length;
            return seq[i];
        }
    }

    // Aparência de uma Uma gerada a partir de um molde comum + cores + acessórios
    public class UmaLook
    {
        public string Hair = "#7a4a2a", HairDark = "#5a3418", Eye = "#7b5cc4";
        public string Outfit = "#6a4fa8", OutfitShade = "#53408a", Trim = "#f4f4f4";
        public string Socks = "#f4f4f4", Shoes = "#3a2a3a";
        public string X = "#ffffff", Y = "#ffffff", Z = "#ffffff";
        public bool LongHair;
        // "linha:coluna:pixels" (espaço = não altera)
        public string[] Overlays = new string[0];

        private static readonly string[] head =
        {
            "....kk......kk....",
            "...kHhk....khHk...",
            "...kHHhkkkkhHHk...",
            "..kHHHHHHHHHHHHk..",
            ".kHHHHHHHHHHHHHHk.",
            ".kHHHHhHHHHhHHHHk.",
            ".kHHHHHHHHHHHHHHk.",
            ".kHHsHHHHsHHHHsHk.",
            ".kHsssssssssssHHk.",
            ".kHsskksssskkssHk.",
            ".kHsskesssskessHk.",
            ".kHssssssssssssHk.",
            ".kHHsoosskssoosHk.",
            "..kHHssssssssHHk..",
        };
        private static readonly string[] body =
        {
            "..kHHkAAAAAAkHHk..",
            "...kkACAAAACAkk...",
            "....kAAaAAaAAk....",
            "TT.ksAAAAAAAAsk...",
            "tTTkskAAAAAAkskk..",
            ".tTTkkCCCCCCkk....",
            "..tkkCCCCCCCCk....",
        };
        private static readonly string[] legsA = { "....kssk..kssk....", "....kLLk..kLLk....", "...kSSSk.kSSSk...." };
        private static readonly string[] legsB = { "...kssk....kssk...", "..kLLk......kLLk..", ".kSSSk.....kSSSk.." };

        public Dictionary<char, Color32> Palette()
        {
            var H = PixelArt.Hex(Hair); var h = PixelArt.Hex(HairDark);
            return new Dictionary<char, Color32>
            {
                {'k', PixelArt.Hex("#221a24")}, {'s', PixelArt.Hex("#ffdcc4")}, {'o', PixelArt.Hex("#ff9fae")},
                {'H', H}, {'h', h}, {'T', H}, {'t', h}, {'e', PixelArt.Hex(Eye)},
                {'A', PixelArt.Hex(Outfit)}, {'a', PixelArt.Hex(OutfitShade)}, {'C', PixelArt.Hex(Trim)},
                {'L', PixelArt.Hex(Socks)}, {'S', PixelArt.Hex(Shoes)}, {'w', PixelArt.Hex("#f6f6f6")},
                {'X', PixelArt.Hex(X)}, {'Y', PixelArt.Hex(Y)}, {'Z', PixelArt.Hex(Z)},
            };
        }

        public string[] Frame(bool b)
        {
            var rows = new List<char[]>();
            foreach (var r in PixelArt.Concat(PixelArt.Concat(head, body), b ? legsB : legsA)) rows.Add(r.ToCharArray());

            if (LongHair)
                for (int y = 12; y <= 19; y++)
                {
                    Put(rows, y, 1, y == 19 ? 'k' : 'k'); Put(rows, y, 2, y == 19 ? 'k' : 'H');
                    Put(rows, y, 16, 'k'); Put(rows, y, 15, y == 19 ? 'k' : 'H');
                }

            foreach (var o in Overlays)
            {
                var p = o.Split(new[] { ':' }, 3);
                int y = int.Parse(p[0]), x = int.Parse(p[1]);
                for (int i = 0; i < p[2].Length; i++)
                    if (p[2][i] != ' ' && y < rows.Count && x + i < rows[y].Length) rows[y][x + i] = p[2][i];
            }

            var result = new string[rows.Count];
            for (int i = 0; i < rows.Count; i++) result[i] = new string(rows[i]);
            return result;
        }

        private static void Put(List<char[]> rows, int y, int x, char c)
        {
            if (rows[y][x] == '.') rows[y][x] = c;
        }
    }
}
