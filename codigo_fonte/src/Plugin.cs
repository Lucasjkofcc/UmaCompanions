// Uma Companions — mod de Hollow Knight (BepInEx 5)
// Agnes Tachyon, Manhattan Cafe e Haru Urara acompanham o Cavaleiro; outras Umamusume estão perdidas por Hallownest.
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace UmaCompanions
{
    [BepInPlugin("com.umacompanions.hollowknight", "Uma Companions", "2.3.0")]
    public class UmaCompanionsPlugin : BaseUnityPlugin
    {
        internal static UmaCompanionsPlugin Instance;
        internal static BepInEx.Logging.ManualLogSource Log;

        internal ConfigEntry<bool> EnableTachyon;
        internal ConfigEntry<bool> EnableUrara;
        internal ConfigEntry<bool> EnableCafe;
        internal ConfigEntry<bool> EnableLostUmas;
        internal ConfigEntry<float> TalkCooldown;
        internal ConfigEntry<float> SpriteHeight;
        internal ConfigEntry<float> PlayerHeight;
        internal ConfigEntry<float> PlayAsSpeedBonus;
        internal ConfigEntry<bool> EnableTraits;
        internal ConfigEntry<bool> GolshiInverts;
        internal ConfigEntry<bool> DebugMode;
        internal ConfigEntry<bool> DebugUnlockAll;
        internal static string SpriteDir;

        internal readonly List<Companion> Companions = new List<Companion>();
        internal Companion Tachyon, Urara, Cafe;
        internal GameObject Root;
        internal SaveData Save;

        private string lastScene;
        private float sceneEnterTime;
        private int loadedProfile = -1;

        private void Awake()
        {
            Instance = this;
            Log = Logger;
            EnableTachyon = Config.Bind("Companheiras", "AgnesTachyon", true, "Mostrar a Agnes Tachyon");
            EnableUrara = Config.Bind("Companheiras", "HaruUrara", true, "Mostrar a Haru Urara");
            EnableCafe = Config.Bind("Companheiras", "ManhattanCafe", true, "Mostrar a Manhattan Cafe");
            EnableLostUmas = Config.Bind("Historia", "UmasPerdidas", true, "Espalhar as outras Umamusume por Hallownest");
            TalkCooldown = Config.Bind("Geral", "CooldownConversa", 45f, "Segundos entre os efeitos de cada companheira");
            SpriteHeight = Config.Bind("Visual", "AlturaSprites", 1.7f, "Altura das imagens PNG no jogo (o Cavaleiro tem ~1.3)");
            PlayerHeight = Config.Bind("JogarComo", "Altura", 1.6f, "Altura da Uma controlada no jogo (o Cavaleiro tem ~1.3)");
            PlayAsSpeedBonus = Config.Bind("JogarComo", "BonusVelocidade", 20f, "Velocidade de corrida extra (%) enquanto joga com uma Uma. Cada Uma usa mais ou menos desse valor (Suzuka: o dobro ou mais). 0 = sem bônus.");
            EnableTraits = Config.Bind("JogarComo", "Habilidades", true, "Cada Uma tem uma habilidade própria. Desligado: todas são iguais.");
            GolshiInverts = Config.Bind("JogarComo", "GoldShipInverteControles", true, "A Gold Ship às vezes inverte os controles por 3 segundos. Desligado: ela só dispara.");
            DebugMode = Config.Bind("Debug", "ModoDebug", false, "Mostra no menu de pausa um painel para teleportar até cada Uma perdida e liberar todas no Jogar como.");
            DebugUnlockAll = Config.Bind("Debug", "LiberarTodas", false, "Com o modo debug ligado: todas as Umas ficam disponíveis no Jogar como, mesmo sem encontrá-las.");
            SpriteDir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location), "sprites");

            Root = new GameObject("UmaCompanions");
            DontDestroyOnLoad(Root);
            Root.AddComponent<DialogueUI>();
            Root.AddComponent<PlayAs>();
            Root.AddComponent<Traits>();
            Root.AddComponent<Reactions>();
            Root.AddComponent<DebugMode>();

            if (EnableUrara.Value)
                Companions.Add(Urara = Companion.Create(Root.transform, new HaruUrara(), 1.3f));
            if (EnableTachyon.Value)
                Companions.Add(Tachyon = Companion.Create(Root.transform, new AgnesTachyon(), 2.4f));
            if (EnableCafe.Value)
                Companions.Add(Cafe = Companion.Create(Root.transform, new ManhattanCafe(), 3.4f));

            Logger.LogInfo("Uma Companions carregado! Urara~!");
        }

        internal static HeroController Hero
        {
            get { try { return HeroController.SilentInstance; } catch { return null; } }
        }

        // Altura dos pés do Cavaleiro: base da caixa de colisão dele (é onde ele pisa).
        // O "centro - 0.65" que o mod usava antes deixava a Uma controlada flutuando.
        private static HeroController feetHero;
        private static Collider2D feetCollider;
        internal static float HeroFeet()
        {
            var h = Hero;
            if (h == null) return 0f;
            if (h != feetHero)
            {
                feetHero = h;
                feetCollider = null;
                foreach (var c in h.GetComponents<Collider2D>())
                    if (!c.isTrigger) { feetCollider = c; break; }
            }
            if (feetCollider != null && feetCollider.enabled) return feetCollider.bounds.min.y;
            return h.transform.position.y - 0.65f;
        }

        internal static bool InGameplay()
        {
            try
            {
                var gm = GameManager.instance;
                var hero = Hero;
                return gm != null && hero != null && gm.IsGameplayScene() && hero.gameObject.activeInHierarchy;
            }
            catch { return false; }
        }

        internal static bool HeroSettled()
        {
            var h = Hero;
            if (h == null) return false;
            try
            {
                return h.cState.onGround && h.acceptingInput && !GameManager.instance.IsInSceneTransition
                       && h.transitionState == GlobalEnums.HeroTransitionState.WAITING_TO_TRANSITION;
            }
            catch { return false; }
        }

        internal string CurrentScene { get { return lastScene; } }
        internal float TimeInScene { get { return Time.time - sceneEnterTime; } }

        private void Update()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (scene != lastScene)
            {
                lastScene = scene;
                sceneEnterTime = Time.time;
                foreach (var c in Companions) c.OnSceneChanged();
                DialogueUI.Instance.Close();
                if (LostUmas.Instance != null) LostUmas.Instance.OnSceneChanged(scene);
            }

            bool active = InGameplay();
            foreach (var c in Companions) c.gameObject.SetActive(active && !c.Hidden);
            if (!active) { Speed.Update(null); return; }

            // Carrega o progresso do slot de save atual
            int profile = GameManager.instance.profileID;
            if (profile != loadedProfile)
            {
                loadedProfile = profile;
                Save = SaveData.Load(profile);
                Speed.ClearBuff(); // o buff não passa de um save para outro
                if (LostUmas.Instance == null && EnableLostUmas.Value) Root.AddComponent<LostUmas>();
                if (LostUmas.Instance != null) LostUmas.Instance.OnSceneChanged(scene);
            }

            Speed.Update(Hero);
            Story.Tick();
        }

        private void OnDestroy() { Speed.Restore(); }

        // ---------- Velocidade (buff temporário + bênção permanente) ----------
        internal static class Speed
        {
            private static HeroController hero;
            private static float baseRun, baseRunCh, baseRunChCombo;
            private const float MaxMult = 2.4f; // buffs somados não passam disso (rápido demais atravessa coisas)
            private static float applied = 1f;
            private static float buffLeft, buffMult = 1f;

            public static bool BuffActive { get { return buffLeft > 0f; } }
            public static float Multiplier { get { return applied; } }
            public static float BuffLeft { get { return Mathf.Max(0, buffLeft); } }

            public static void ClearBuff() { buffLeft = 0f; buffMult = 1f; }

            public static void Give(float seconds, float mult)
            {
                buffMult = BuffActive ? Mathf.Max(buffMult, mult) : mult;
                buffLeft = Mathf.Max(buffLeft, seconds);
            }

            // O tempo do buff só corre quando o jogador controla o Cavaleiro
            // (não gasta em cutscene, troca de cena, queda para outra sala, diálogo etc.)
            internal static bool Controllable(HeroController h)
            {
                try
                {
                    return h.acceptingInput && !GameManager.instance.IsInSceneTransition
                           && h.transitionState == GlobalEnums.HeroTransitionState.WAITING_TO_TRANSITION
                           && !DialogueUI.Instance.IsOpen;
                }
                catch { return false; }
            }

            public static void Update(HeroController h)
            {
                if (h != hero)
                {
                    Restore();
                    hero = h;
                    if (h == null) return;
                    baseRun = h.RUN_SPEED; baseRunCh = h.RUN_SPEED_CH; baseRunChCombo = h.RUN_SPEED_CH_COMBO;
                    applied = 1f;
                }
                if (h == null) return;
                if (BuffActive && Controllable(h)) buffLeft -= Time.deltaTime;
                var save = Instance.Save;
                float mult = (BuffActive ? buffMult : 1f) * (save != null && save.Blessing ? 1.15f : 1f) * PlayAs.SpeedBonus * Traits.BoostMult;
                mult = Mathf.Min(mult, MaxMult);
                if (!Mathf.Approximately(mult, applied))
                {
                    h.RUN_SPEED = baseRun * mult;
                    h.RUN_SPEED_CH = baseRunCh * mult;
                    h.RUN_SPEED_CH_COMBO = baseRunChCombo * mult;
                    applied = mult;
                }
            }

            public static void Restore()
            {
                if (hero != null && applied != 1f)
                {
                    hero.RUN_SPEED = baseRun; hero.RUN_SPEED_CH = baseRunCh; hero.RUN_SPEED_CH_COMBO = baseRunChCombo;
                }
                applied = 1f;
                hero = null;
            }
        }
    }
}
