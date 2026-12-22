using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    // "Jogar como": troca o visual do Cavaleiro por uma Umamusume.
    // O Cavaleiro continua lá (física, golpes, efeitos); só o desenho dele é escondido com
    // Renderer.forceRenderingOff, que o jogo nunca mexe. Assim, renderer.enabled continua dizendo
    // quando o jogo quer o Cavaleiro visível (cutscenes, sonhos etc.), e a Uma segue isso.
    // A pose vem do clipe que o tk2dSpriteAnimator do Cavaleiro está tocando.
    public class PlayAs : MonoBehaviour
    {
        public static PlayAs Instance;

        // id, nome no menu. "" = o próprio Cavaleiro.
        public static readonly string[][] Options =
        {
            new[] { "", "Cavaleiro" },
            new[] { "tachyon", "Agnes Tachyon" },
            new[] { "cafe", "Manhattan Cafe" },
            new[] { "spe", "Special Week" },
            new[] { "suzuka", "Silence Suzuka" },
            new[] { "teio", "Tokai Teio" },
            new[] { "mcqueen", "Mejiro McQueen" },
            new[] { "oguri", "Oguri Cap" },
            new[] { "golshi", "Gold Ship" },
            new[] { "kitasan", "Kitasan Black" },
        };

        // Estados com quadros que se repetem; os outros param no último quadro
        private static readonly HashSet<string> Looping = new HashSet<string> { "idle", "walk", "run", "dash", "djump", "focus", "attackdown", "emote", "cheer" };
        private static readonly Dictionary<string, float> Fps = new Dictionary<string, float>
        {
            { "idle", 5f }, { "walk", 10f }, { "run", 12f }, { "dash", 20f }, { "djump", 16f }, { "land", 14f },
            { "attack", 18f }, { "attackdown", 16f }, { "hurt", 10f }, { "death", 8f }, { "focus", 6f }, { "cast", 12f }, { "emote", 6f }, { "cheer", 8f },
        };

        private static readonly Dictionary<string, Dictionary<string, Sprite[]>> cache = new Dictionary<string, Dictionary<string, Sprite[]>>();
        private readonly HashSet<string> loggedClips = new HashSet<string>();
        private SpriteRenderer sr;
        private Dictionary<string, Sprite[]> set;
        private string setId;
        private string state = "idle";
        private string lastClip;
        private float stateStart;
        private float hurtUntil;
        private static float cheerUntil;

        // Comemoração (ex.: achou uma Uma perdida). Só aparece com os pés no chão e parada.
        public static void Cheer(float seconds = 2f) { cheerUntil = Time.time + seconds; }
        private MeshRenderer heroRenderer;
        private tk2dSpriteAnimator heroAnim;
        private Rigidbody2D heroBody;
        private HeroController boundHero;

        // Personagem escolhida e liberada. Uma que ainda não foi encontrada neste save conta como o Cavaleiro
        // (a escolha fica guardada e volta sozinha quando ela for encontrada).
        public static string CurrentId
        {
            get
            {
                var p = UmaCompanionsPlugin.Instance;
                if (p == null) return "";
                if (p.Save == null) return ""; // sem save carregado (menu): Cavaleiro
                string id = p.Save.PlayAs;
                return Unlocked(id) ? id : "";
            }
        }

        // Tachyon e Cafe estão com você desde o começo; as outras, só depois de encontradas
        public static bool Unlocked(string id)
        {
            if (id == "" || id == "tachyon" || id == "cafe") return true;
            var p = UmaCompanionsPlugin.Instance;
            if (p == null) return false;
            if (!p.EnableLostUmas.Value) return true; // sem Umas perdidas não há como encontrá-las
            if (DebugMode.UnlockAll) return true;
            return p.Save != null && p.Save.IsFound(id);
        }

        public static int UnlockedCount
        {
            get { int n = 0; foreach (var o in Options) if (o[0] != "" && Unlocked(o[0])) n++; return n; }
        }

        // Bônus de velocidade de corrida enquanto joga com uma Uma (1 = nenhum)
        public static float SpeedBonus
        {
            get
            {
                var p = UmaCompanionsPlugin.Instance;
                if (p == null || !Active || !UmaCompanionsPlugin.InGameplay()) return 1f;
                return 1f + Mathf.Max(0f, p.PlayAsSpeedBonus.Value) * Traits.SpeedFactor / 100f;
            }
        }
        public static bool Active { get { return CurrentId != ""; } }

        public static string CurrentName
        {
            get
            {
                foreach (var o in Options) if (o[0] == CurrentId) return o[1];
                return Options[0][1];
            }
        }

        // Avança/volta na lista de personagens (usado pelo menu de pausa)
        public static void Cycle(int dir)
        {
            int i = 0;
            for (int k = 0; k < Options.Length; k++) if (Options[k][0] == CurrentId) i = k;
            // pula as que ainda não foram encontradas
            for (int step = 0; step < Options.Length; step++)
            {
                i = (i + dir + Options.Length) % Options.Length;
                if (Unlocked(Options[i][0])) break;
            }
            var save = UmaCompanionsPlugin.Instance.Save;
            if (save == null) return;
            save.PlayAs = Options[i][0];
            swapLineAt = Time.time + 0.3f; // comenta a troca logo depois de despausar
        }

        private static float swapLineAt = -1f;

        private static void SwapComment()
        {
            if (swapLineAt < 0 || Time.time < swapLineAt || Paused()) return;
            swapLineAt = -1f;
            foreach (var c in UmaCompanionsPlugin.Instance.Companions)
                if (c.gameObject.activeInHierarchy)
                {
                    c.Say(c.Character.SwapLine(CurrentId, CurrentName), 4f);
                    return;
                }
        }

        private void Awake()
        {
            Instance = this;
            var go = new GameObject("UmaPlayer");
            go.transform.SetParent(transform, false);
            sr = go.AddComponent<SpriteRenderer>();
            sr.enabled = false;
        }

        private void LateUpdate()
        {
            SwapComment();
            var hero = UmaCompanionsPlugin.Hero;
            string id = CurrentId;
            if (hero != boundHero) Bind(hero);

            bool want = id != "" && hero != null && heroRenderer != null && UmaCompanionsPlugin.InGameplay();
            string key = id + "@" + UmaCompanionsPlugin.Instance.PlayerHeight.Value;
            if (want && setId != key)
            {
                set = LoadFrames(id, UmaCompanionsPlugin.Instance.PlayerHeight.Value);
                setId = key;
                if (set == null) UmaCompanionsPlugin.Log.LogWarning("Sem sprites jogáveis para '" + id + "' em sprites/player/");
            }
            if (!want || set == null)
            {
                if (heroRenderer != null) heroRenderer.forceRenderingOff = false;
                sr.enabled = false;
                return;
            }

            heroRenderer.forceRenderingOff = true;
            // O jogo esconde o Cavaleiro em algumas cenas: esconde a Uma também
            sr.enabled = heroRenderer.enabled && hero.gameObject.activeInHierarchy;
            if (!sr.enabled) return;

            sr.sortingLayerID = heroRenderer.sortingLayerID;
            sr.sortingOrder = heroRenderer.sortingOrder;

            string clip = heroAnim != null && heroAnim.CurrentClip != null ? heroAnim.CurrentClip.name : "";
            if (clip != lastClip)
            {
                lastClip = clip;
                if (loggedClips.Add(clip)) UmaCompanionsPlugin.Log.LogDebug("Clipe do Cavaleiro: " + clip);
                string s = StateFor(clip, hero);
                if (s == "hurt") hurtUntil = Time.time + 1.3f;
                SetState(s);
            }
            else if (IsAir(state) && state != "djump")
            {
                SetState(AirState(hero)); // sobe → pico → cai, conforme a velocidade
            }

            // Parada: comemora se tiver motivo; depois de um tempo sem fazer nada, faz pose de espera
            string shown = state;
            float since = Time.time - stateStart;
            if (state == "idle" && hero.cState.onGround)
            {
                if (Time.time < cheerUntil && set.ContainsKey("cheer")) shown = "cheer";
                else if (since > 6f && set.ContainsKey("emote")) { shown = "emote"; since -= 6f; }
            }

            Sprite[] frames;
            if (!set.TryGetValue(shown, out frames) || frames.Length == 0) frames = set["idle"];
            float fps;
            if (!Fps.TryGetValue(shown, out fps)) fps = 10f;
            if (shown == "run" && heroBody != null) fps *= Mathf.Clamp(Mathf.Abs(heroBody.linearVelocity.x) / 8.3f, 0.7f, 1.8f);
            int n = (int)(since * fps);
            sr.sprite = frames[Looping.Contains(shown) ? n % frames.Length : Mathf.Min(n, frames.Length - 1)];

            bool right = hero.cState.facingRight;
            if (state == "wall") right = !right; // na parede o Cavaleiro olha para fora; a pose é de frente para a parede
            sr.flipX = !right;

            Vector3 hp = hero.transform.position;
            float footY = UmaCompanionsPlugin.HeroFeet();
            float gy;
            // No chão: cola no piso de verdade logo abaixo (cobre folga na caixa de colisão)
            if (hero.cState.onGround && PixelArt.FindGround(new Vector2(hp.x, footY + 0.3f), 1f, out gy)) footY = gy;
            // Move só o objeto da Uma. Este componente fica no objeto raiz do mod, que também é pai das
            // companheiras e das Umas perdidas: mover "transform" arrastaria todas junto com o Cavaleiro.
            sr.transform.position = new Vector3(hp.x, footY, hp.z - 0.001f);

            // Pisca enquanto está invulnerável depois de levar dano
            var c = Color.white;
            if (Time.time < hurtUntil) c.a = Mathf.PingPong(Time.time * 8f, 1f) < 0.5f ? 0.45f : 1f;
            sr.color = c;
        }

        private void Bind(HeroController hero)
        {
            if (heroRenderer != null) heroRenderer.forceRenderingOff = false;
            boundHero = hero;
            heroRenderer = hero != null ? hero.GetComponent<MeshRenderer>() : null;
            heroAnim = hero != null ? hero.GetComponent<tk2dSpriteAnimator>() : null;
            heroBody = hero != null ? hero.GetComponent<Rigidbody2D>() : null;
            lastClip = null;
        }

        private void SetState(string s)
        {
            if (s == state) return;
            state = s;
            stateStart = Time.time;
        }

        private static bool IsAir(string s) { return s == "jump" || s == "peak" || s == "fall" || s == "djump"; }

        private string AirState(HeroController hero)
        {
            float vy = heroBody != null ? heroBody.linearVelocity.y : 0f;
            return vy > 4f ? "jump" : vy < -4f ? "fall" : "peak";
        }

        // Nome do clipe do Cavaleiro → pose da Uma
        private string StateFor(string clip, HeroController hero)
        {
            string c = clip.ToLowerInvariant();
            if (c.Contains("death")) return "death";
            if (c.Contains("recoil") || c.Contains("stun") || c == "hurt" || c.Contains("damage")) return "hurt";
            if (c.Contains("upslash") || c.Contains("up slash")) return "attackup";
            if (c.Contains("downslash") || c.Contains("down slash")) return "attackdown";
            if (c.Contains("slash") || c.Contains("cyclone") || c.StartsWith("na ")) return "attack";
            if (c.Contains("focus")) return "focus";
            if (c.Contains("fireball") || c.Contains("scream") || c.Contains("quake") || c.Contains("cast")) return "cast";
            if (c.Contains("double jump")) return "djump";
            if (c.Contains("wall slide") || c.Contains("wallslide") || c.Contains("wall cling")) return "wall";
            if (c.Contains("dash") || c.StartsWith("sd ")) return "dash";
            if (c.Contains("lookup") || c.Contains("look up")) return "lookup";
            if (c.Contains("sit") || c.Contains("lookdown") || c.Contains("look down") || c.Contains("prostrate")
                || c.Contains("wake") || c.Contains("collect") || c.Contains("kneel")) return "sit";
            if (c.Contains("land")) return "land";
            if (c.Contains("run")) return "run";
            if (c.Contains("walk")) return "walk";
            if (c.Contains("airborne") || c.Contains("jump") || c.Contains("fall")) return AirState(hero);
            if (!hero.cState.onGround) return AirState(hero);
            return "idle";
        }

        // Quadros de sprites/player/<id>/<estado><n>.png e info.txt (linha dos pés, altura parada)
        // Também usado pelas companheiras (pose sentada no banco). worldHeight = altura da Uma parada no jogo.
        public static Dictionary<string, Sprite[]> LoadFrames(string id, float worldHeight)
        {
            Dictionary<string, Sprite[]> d;
            string ck = id + "@" + worldHeight;
            if (cache.TryGetValue(ck, out d)) return d;
            string dir = System.IO.Path.Combine(System.IO.Path.Combine(UmaCompanionsPlugin.SpriteDir, "player"), id);
            if (!System.IO.Directory.Exists(dir))
            {
                cache[ck] = null;
                return null;
            }
            int baseline = 0, height = 50;
            string info = System.IO.Path.Combine(dir, "info.txt");
            if (System.IO.File.Exists(info))
                foreach (var line in System.IO.File.ReadAllLines(info))
                {
                    var kv = line.Split('=');
                    if (kv.Length != 2) continue;
                    if (kv[0].Trim() == "baseline") int.TryParse(kv[1], out baseline);
                    if (kv[0].Trim() == "height") int.TryParse(kv[1], out height);
                }
            float ppu = height / Mathf.Max(0.5f, worldHeight);

            d = new Dictionary<string, Sprite[]>();
            foreach (var s in new[] { "idle", "walk", "run", "dash", "jump", "peak", "fall", "djump", "land", "wall",
                                      "attack", "attackup", "attackdown", "hurt", "death", "focus", "cast", "sit", "lookup", "emote", "cheer" })
            {
                var list = new List<Sprite>();
                for (int i = 1; i <= 32; i++)
                {
                    string p = System.IO.Path.Combine(dir, s + i + ".png");
                    if (!System.IO.File.Exists(p)) break;
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (!tex.LoadImage(System.IO.File.ReadAllBytes(p))) break;
                    tex.filterMode = FilterMode.Point;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    list.Add(Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                        new Vector2(0.5f, (float)baseline / tex.height), ppu));
                }
                if (list.Count > 0) d[s] = list.ToArray();
            }
            if (!d.ContainsKey("idle")) { cache[ck] = null; return null; }
            cache[ck] = d;
            return d;
        }

        private void OnDestroy()
        {
            if (heroRenderer != null) heroRenderer.forceRenderingOff = false;
        }

        // ---------- Painel no menu de pausa ----------
        private GUIStyle panel, title, label, button;

        private static bool Paused()
        {
            try
            {
                var gm = GameManager.instance;
                return gm != null && (gm.isPaused || gm.gameState == GlobalEnums.GameState.PAUSED);
            }
            catch { return false; }
        }

        private void OnGUI()
        {
            if (!Paused()) return;
            if (panel == null)
            {
                var bg = new Texture2D(1, 1); bg.SetPixel(0, 0, new Color(0.03f, 0.03f, 0.06f, 0.88f)); bg.Apply();
                panel = new GUIStyle(GUI.skin.box); panel.normal.background = bg;
                title = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                title.normal.textColor = new Color(1f, 0.75f, 0.85f);
                label = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
                label.normal.textColor = Color.white;
                button = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
            }
            var trait = Traits.Current;
            var r = new Rect(Screen.width - 410, 20, 390, trait != null ? 196 : 136);
            GUI.Box(r, GUIContent.none, panel);
            GUI.Label(new Rect(r.x, r.y + 8, r.width, 26), "Uma Companions - Jogar como", title);
            if (GUI.Button(new Rect(r.x + 14, r.y + 46, 44, 44), "<", button)) Cycle(-1);
            GUI.Label(new Rect(r.x + 60, r.y + 46, r.width - 120, 44), CurrentName, label);
            if (GUI.Button(new Rect(r.x + r.width - 58, r.y + 46, 44, 44), ">", button)) Cycle(1);
            if (hintStyle == null) hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter };
            int total = Options.Length - 1, open = UnlockedCount;
            string bonus = Active && UmaCompanionsPlugin.Instance.PlayAsSpeedBonus.Value > 0f
                ? "Velocidade +" + Mathf.RoundToInt((SpeedBonus - 1f) * 100f) + "%   ·   " : "";
            hintStyle.normal.textColor = Active ? new Color(0.6f, 1f, 0.7f) : new Color(0.75f, 0.75f, 0.82f);
            GUI.Label(new Rect(r.x, r.y + 96, r.width, 30), bonus + "Liberadas: " + open + "/" + total
                + (open < total ? " (encontre mais Umas)" : ""), hintStyle);
            if (trait != null)
            {
                if (traitStyle == null)
                {
                    traitStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.UpperCenter, wordWrap = true };
                    traitStyle.normal.textColor = new Color(1f, 0.9f, 0.55f);
                }
                GUI.Label(new Rect(r.x + 10, r.y + 128, r.width - 20, 62), trait.Title + "\n" + trait.Text, traitStyle);
            }
            DrawProgress(new Rect(r.x, r.yMax + 10, r.width, 0));
        }

        private GUIStyle rowStyle, hintStyle, traitStyle;

        // Umas encontradas / que faltam (com a região), Bênção e buff de velocidade
        private void DrawProgress(Rect r)
        {
            var plugin = UmaCompanionsPlugin.Instance;
            var save = plugin.Save;
            if (save == null || !plugin.EnableLostUmas.Value) return;
            if (rowStyle == null) rowStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = false };
            var lost = UmaRoster.Lost;
            float rowH = 21f;
            r.height = 44 + lost.Count * rowH + (save.Blessing ? rowH : 0) + 8;
            GUI.Box(r, GUIContent.none, panel);
            GUI.Label(new Rect(r.x, r.y + 6, r.width, 26), "Umas encontradas: " + save.FoundCount + "/" + lost.Count, title);
            float y = r.y + 38;
            foreach (var u in lost)
            {
                bool found = save.IsFound(u.Id);
                rowStyle.normal.textColor = found ? u.Color : new Color(0.6f, 0.6f, 0.68f);
                GUI.Label(new Rect(r.x + 16, y, r.width - 24, rowH), found ? u.Name + "  (em Dirtmouth)" : "???  -  " + u.RegionName, rowStyle);
                y += rowH;
            }
            if (save.Blessing)
            {
                rowStyle.normal.textColor = new Color(1f, 0.85f, 0.4f);
                GUI.Label(new Rect(r.x + 16, y, r.width - 24, rowH), "Bênção da Pista: +15% de velocidade", rowStyle);
            }
        }
    }
}
