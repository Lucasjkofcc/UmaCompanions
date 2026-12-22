// Uma Companions — mod de Hollow Knight (BepInEx 5)
// Agnes Tachyon, Manhattan Cafe e Haru Urara acompanham o Cavaleiro; outras Umamusume estão perdidas por Hallownest.
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace UmaCompanions
{
    [BepInPlugin("com.umacompanions.hollowknight", "Uma Companions", "2.1.0")]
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
            SpriteDir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Info.Location), "sprites");

            Root = new GameObject("UmaCompanions");
            DontDestroyOnLoad(Root);
            Root.AddComponent<DialogueUI>();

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
            foreach (var c in Companions) c.gameObject.SetActive(active);
            if (!active) { Speed.Update(null); return; }

            // Carrega o progresso do slot de save atual
            int profile = GameManager.instance.profileID;
            if (profile != loadedProfile)
            {
                loadedProfile = profile;
                Save = SaveData.Load(profile);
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
            private static float applied = 1f;
            private static float buffUntil, buffMult = 1f;

            public static bool BuffActive { get { return Time.time < buffUntil; } }
            public static float BuffLeft { get { return Mathf.Max(0, buffUntil - Time.time); } }

            public static void Give(float seconds, float mult)
            {
                buffMult = BuffActive ? Mathf.Max(buffMult, mult) : mult;
                buffUntil = Mathf.Max(buffUntil, Time.time + seconds);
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
                var save = Instance.Save;
                float mult = (BuffActive ? buffMult : 1f) * (save != null && save.Blessing ? 1.15f : 1f);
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
