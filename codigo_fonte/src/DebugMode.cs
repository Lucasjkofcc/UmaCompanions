using UnityEngine;

namespace UmaCompanions
{
    // Modo debug ([Debug] ModoDebug = true): painel no menu de pausa para teleportar até cada Uma perdida
    // (ou o acampamento) e liberar todas no "Jogar como" sem tê-las encontrado.
    public class DebugMode : MonoBehaviour
    {
        // Sala de chegada por Uma e a entrada usada. As entradas foram conferidas nos arquivos de fase do jogo.
        private static readonly string[][] Targets =
        {
            // id, sala, entrada
            new[] { "spe", "Crossroads_01", "top1" },         // pelo poço de Dirtmouth
            new[] { "suzuka", "Fungus1_01", "right1" },
            new[] { "oguri", "Fungus2_01", "right1" },
            new[] { "teio", "Ruins1_01", "left1" },
            new[] { "mcqueen", "Fungus3_01", "right1" },
            new[] { "golshi", "Deepnest_01", "right1" },
            new[] { "rice", "RestingGrounds_02", "right1" },
            new[] { "kitasan", "Mines_01", "left1" },
        };

        public static bool Enabled { get { var p = UmaCompanionsPlugin.Instance; return p != null && p.DebugMode.Value; } }
        public static bool UnlockAll { get { var p = UmaCompanionsPlugin.Instance; return Enabled && p.DebugUnlockAll.Value; } }

        private string pendingScene, pendingGate;
        private GUIStyle panel, title, button, small;

        private void Update()
        {
            if (pendingScene == null || PausedNow()) return;
            var hero = UmaCompanionsPlugin.Hero;
            var gm = GameManager.instance;
            if (hero == null || gm == null || !UmaCompanionsPlugin.InGameplay() || gm.IsInSceneTransition) return;
            string scene = pendingScene, gate = pendingGate;
            pendingScene = pendingGate = null;
            try
            {
                UmaCompanionsPlugin.Log.LogInfo("[Debug] Teleportando para " + scene + " (" + gate + ")");
                DialogueUI.Instance.Close();
                gm.BeginSceneTransition(new GameManager.SceneLoadInfo
                {
                    SceneName = scene,
                    EntryGateName = gate,
                    HeroLeaveDirection = GlobalEnums.GatePosition.unknown,
                    EntryDelay = 0f,
                    WaitForSceneTransitionCameraFade = false,
                    Visualization = GameManager.SceneLoadVisualizations.Default,
                    AlwaysUnloadUnusedAssets = true,
                });
            }
            catch (System.Exception e) { UmaCompanionsPlugin.Log.LogWarning("[Debug] Falha ao teleportar: " + e); }
        }

        private static bool PausedNow()
        {
            try { var gm = GameManager.instance; return gm != null && (gm.isPaused || gm.gameState == GlobalEnums.GameState.PAUSED); }
            catch { return false; }
        }

        // Fecha o menu de pausa; o teleporte acontece quando o jogo voltar a rodar
        private void Go(string scene, string gate)
        {
            pendingScene = scene; pendingGate = gate;
            try { UIManager.instance.TogglePauseGame(); }
            catch (System.Exception e) { UmaCompanionsPlugin.Log.LogWarning("[Debug] Não consegui fechar o menu: " + e.Message); }
        }

        private void OnGUI()
        {
            if (!Enabled || !PausedNow()) return;
            var plugin = UmaCompanionsPlugin.Instance;
            if (panel == null)
            {
                var bg = new Texture2D(1, 1); bg.SetPixel(0, 0, new Color(0.08f, 0.02f, 0.02f, 0.9f)); bg.Apply();
                panel = new GUIStyle(GUI.skin.box); panel.normal.background = bg;
                title = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                title.normal.textColor = new Color(1f, 0.55f, 0.45f);
                button = new GUIStyle(GUI.skin.button) { fontSize = 15, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(10, 6, 4, 4) };
                small = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
                small.normal.textColor = new Color(0.85f, 0.8f, 0.8f);
            }

            float w = 380, rowH = 32, y0 = 20;
            var r = new Rect(20, y0, w, 108 + (Targets.Length + 1) * (rowH + 4) + 40);
            GUI.Box(r, GUIContent.none, panel);
            GUI.Label(new Rect(r.x, r.y + 6, w, 26), "Uma Companions - DEBUG", title);

            bool all = plugin.DebugUnlockAll.Value;
            if (GUI.Button(new Rect(r.x + 12, r.y + 38, w - 24, rowH), (all ? "[X] " : "[  ] ") + "Liberar todas para jogar", button))
                plugin.DebugUnlockAll.Value = !all;

            float y = r.y + 38 + rowH + 14;
            GUI.Label(new Rect(r.x + 12, y, w - 24, 22), "Teleportar (fecha o menu e vai):", small);
            y += 24;
            var save = plugin.Save;
            foreach (var t in Targets)
            {
                LostUma u = null;
                foreach (var l in UmaRoster.Lost) if (l.Id == t[0]) u = l;
                if (u == null) continue;
                bool found = save != null && save.IsFound(u.Id);
                string label = u.Name + "  -  " + u.RegionName + (found ? "  (já encontrada)" : "");
                if (GUI.Button(new Rect(r.x + 12, y, w - 24, rowH), label, button))
                {
                    // Esquece a sala guardada: ela aparece na sala de chegada (a primeira da região que você visitar)
                    if (save != null) save.ClearSpot("spot_" + u.Id);
                    Go(t[1], t[2]);
                }
                y += rowH + 4;
            }
            if (GUI.Button(new Rect(r.x + 12, y, w - 24, rowH), "Dirtmouth  -  acampamento das encontradas", button))
                Go(LostUmas.TownScene, "left1");
            y += rowH + 8;
            GUI.Label(new Rect(r.x + 12, y, w - 24, 34), "Umas já encontradas ficam em Dirtmouth, não na região.", small);
        }
    }
}
