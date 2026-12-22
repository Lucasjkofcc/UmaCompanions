using System;
using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    public struct Line
    {
        public string Speaker;
        public Color Color;
        public string Text;
        public Line(string speaker, Color color, string text) { Speaker = speaker; Color = color; Text = text; }
    }

    // Caixa de diálogo no rodapé da tela, avança com CIMA. Também mostra avisos e balões curtos.
    public class DialogueUI : MonoBehaviour
    {
        public static DialogueUI Instance;

        private readonly List<Line> lines = new List<Line>();
        private int index;
        private Action onDone;
        private Vector3 anchor;
        private int openedFrame;

        private string toast;
        private float toastUntil;

        public bool IsOpen { get { return index < lines.Count; } }

        private void Awake() { Instance = this; }

        public void Show(IEnumerable<Line> conversation, Action done = null)
        {
            lines.Clear();
            lines.AddRange(conversation);
            index = 0;
            onDone = done;
            openedFrame = Time.frameCount;
            var h = UmaCompanionsPlugin.Hero;
            anchor = h != null ? h.transform.position : Vector3.zero;
        }

        // completed = leu até o fim (só então o callback roda)
        public void Close(bool completed = false)
        {
            lines.Clear();
            index = 0;
            var cb = onDone; onDone = null;
            if (completed && cb != null) cb();
        }

        public void Toast(string msg, float seconds = 4f)
        {
            toast = msg;
            toastUntil = Time.time + seconds;
        }

        // Alcance para conversar com uma Uma (companheira ou NPC)
        internal static bool InTalkRange(Vector3 hero, Vector3 pos)
        {
            return Mathf.Abs(hero.x - pos.x) < 1.6f && Mathf.Abs(UmaCompanionsPlugin.HeroFeet() - pos.y) < 1.5f;
        }

        // Só a Uma mais próxima responde ao [Cima], para não falarem todas ao mesmo tempo
        internal static MonoBehaviour ClosestTalker(Vector3 hero)
        {
            MonoBehaviour best = null; float bestD = float.MaxValue;
            System.Action<MonoBehaviour> consider = m =>
            {
                if (m == null || !m.gameObject.activeInHierarchy) return;
                Vector3 p = m.transform.position;
                if (!InTalkRange(hero, p)) return;
                float d = Mathf.Abs(hero.x - p.x);
                if (d < bestD) { bestD = d; best = m; }
            };
            foreach (var c in UmaCompanionsPlugin.Instance.Companions) consider(c);
            if (LostUmas.Instance != null) foreach (var n in LostUmas.Instance.Spawned) consider(n);
            return best;
        }

        // O jogo também usa CIMA (banco, porta, NPC). Quando há uma dessas setas por perto,
        // as Umas não respondem, para não disparar as duas coisas ao mesmo tempo.
        internal static bool GamePromptNearby { get; private set; }
        private float promptCheckAt;

        private void CheckGamePrompts()
        {
            if (Time.unscaledTime < promptCheckAt) return;
            promptCheckAt = Time.unscaledTime + 0.2f;
            bool near = false;
            var h = UmaCompanionsPlugin.Hero;
            if (h != null)
            {
                try
                {
                    if (h.cState.nearBench) near = true;
                    else
                    {
                        Vector2 hp = h.transform.position;
                        foreach (var m in UnityEngine.Object.FindObjectsByType<PromptMarker>(FindObjectsSortMode.None))
                            if (m.gameObject.activeInHierarchy && Vector2.Distance(m.transform.position, hp) < 4f) { near = true; break; }
                    }
                }
                catch { }
            }
            GamePromptNearby = near;
        }

        internal static bool UpPressed()
        {
            try { return InputHandler.Instance.inputActions.up.WasPressed; }
            catch { return false; }
        }

        private void Update()
        {
            CheckGamePrompts();
            if (!IsOpen) return;
            var h = UmaCompanionsPlugin.Hero;
            if (h == null || !UmaCompanionsPlugin.InGameplay()) { Close(); return; }
            // Afastou-se demais: encerra sem concluir
            if (Vector2.Distance(h.transform.position, anchor) > 7f) { Close(); return; }
            if (Time.frameCount > openedFrame && UpPressed())
            {
                index++;
                if (!IsOpen) Close(true);
            }
        }

        private readonly List<Rect> placed = new List<Rect>();

        private GUIStyle box, nameStyle, textStyle, hint, toastStyle, bubble, small;

        private void InitStyles()
        {
            var bg = new Texture2D(1, 1); bg.SetPixel(0, 0, new Color(0.03f, 0.03f, 0.06f, 0.9f)); bg.Apply();
            box = new GUIStyle(GUI.skin.box); box.normal.background = bg;
            nameStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = true };
            textStyle.normal.textColor = Color.white;
            hint = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.LowerRight };
            hint.normal.textColor = new Color(1, 1, 1, 0.6f);
            toastStyle = new GUIStyle(GUI.skin.box) { fontSize = 20, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            toastStyle.normal.background = bg; toastStyle.normal.textColor = new Color(1f, 0.9f, 0.55f);
            bubble = new GUIStyle(GUI.skin.box) { wordWrap = true, alignment = TextAnchor.MiddleCenter, fontSize = 17, padding = new RectOffset(10, 10, 8, 8) };
            bubble.normal.background = bg; bubble.normal.textColor = Color.white;
            small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 16, fontStyle = FontStyle.Bold };
        }

        // Balão acima de um personagem (usado pelas companheiras e NPCs)
        public void DrawBubble(Vector3 worldPos, string text)
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 sp = cam.WorldToScreenPoint(worldPos);
            if (sp.z < 0) return;
            var content = new GUIContent(text);
            float w = Mathf.Min(440, bubble.CalcSize(content).x + 20);
            float hgt = bubble.CalcHeight(content, w);
            var r = new Rect(sp.x - w / 2, Screen.height - sp.y - hgt, w, hgt);
            // Empilha balões que se sobreporiam
            for (int i = 0; i < placed.Count; i++)
                if (placed[i].Overlaps(r)) { r.y = placed[i].y - hgt - 6; i = -1; }
            placed.Add(r);
            GUI.Box(r, content, bubble);
        }

        public void DrawPrompt(Vector3 worldPos, string text, Color color)
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 sp = cam.WorldToScreenPoint(worldPos);
            if (sp.z < 0) return;
            small.normal.textColor = color;
            GUI.Label(new Rect(sp.x - 200, Screen.height - sp.y - 24, 400, 24), text, small);
        }

        private void OnGUI()
        {
            if (!UmaCompanionsPlugin.InGameplay()) return;
            if (box == null) InitStyles();
            placed.Clear();

            // Balões/prompts das personagens
            foreach (var c in UmaCompanionsPlugin.Instance.Companions) c.DrawGUI(this);
            if (LostUmas.Instance != null) LostUmas.Instance.DrawGUI(this);

            if (UmaCompanionsPlugin.Speed.BuffActive)
            {
                small.normal.textColor = new Color(0.6f, 1f, 0.7f);
                GUI.Label(new Rect(Screen.width / 2 - 150, 10, 300, 24), "Super velocidade: " + Mathf.CeilToInt(UmaCompanionsPlugin.Speed.BuffLeft) + "s", small);
            }

            if (toast != null && Time.time < toastUntil)
            {
                var tc = new GUIContent(toast);
                float tw = Mathf.Min(Screen.width - 40, Mathf.Max(520, toastStyle.CalcSize(tc).x + 30));
                float th = Mathf.Max(44, toastStyle.CalcHeight(tc, tw) + 12);
                GUI.Box(new Rect((Screen.width - tw) / 2, 40, tw, th), tc, toastStyle);
            }

            if (IsOpen)
            {
                var l = lines[index];
                float w = Mathf.Min(900, Screen.width - 80), hgt = 150;
                var r = new Rect((Screen.width - w) / 2, Screen.height - hgt - 30, w, hgt);
                GUI.Box(r, GUIContent.none, box);
                nameStyle.normal.textColor = l.Color;
                if (!string.IsNullOrEmpty(l.Speaker))
                    GUI.Label(new Rect(r.x + 20, r.y + 10, w - 40, 30), l.Speaker, nameStyle);
                textStyle.fontStyle = string.IsNullOrEmpty(l.Speaker) ? FontStyle.Italic : FontStyle.Normal;
                GUI.Label(new Rect(r.x + 20, r.y + 44, w - 40, hgt - 60), l.Text, textStyle);
                GUI.Label(new Rect(r.x, r.y, w - 14, hgt - 6), "[Cima] continuar  " + (index + 1) + "/" + lines.Count, hint);
            }
        }
    }
}
