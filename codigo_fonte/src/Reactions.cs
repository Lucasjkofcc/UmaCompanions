using UnityEngine;

namespace UmaCompanions
{
    // As companheiras reagem ao que acontece com o Cavaleiro: dano, vida baixa e volta depois de morrer.
    public class Reactions : MonoBehaviour
    {
        private HeroController bound;
        private float nextHurtLine;
        private bool diedSinceRespawn;
        private bool lowWarned;
        private float benchSince = -1f;
        private string lastRegionScene;
        private readonly System.Collections.Generic.HashSet<string> regionsAnnounced = new System.Collections.Generic.HashSet<string>();
        private float regionLineAt = -1f;
        private LostUma regionUma;
        private bool benchTalked, benchSleep;

        private void Update()
        {
            var hero = UmaCompanionsPlugin.Hero;
            if (hero != bound)
            {
                if (bound != null) { bound.OnTakenDamage -= OnDamage; bound.OnDeath -= OnDeath; }
                bound = hero;
                if (hero != null) { hero.OnTakenDamage += OnDamage; hero.OnDeath += OnDeath; }
            }
            if (hero == null || !UmaCompanionsPlugin.InGameplay()) return;

            var pd = PlayerData.instance;
            if (pd != null && pd.health > 1) lowWarned = false;

            RegionDetector();
            BossWatch();

            // Banco: alguém puxa conversa; depois de um tempo, todas cochilam
            if (Companion.AtBench)
            {
                if (benchSince < 0) { benchSince = Time.time; benchTalked = benchSleep = false; }
                float t = Time.time - benchSince;
                if (!benchTalked && t > 1.5f)
                {
                    benchTalked = true;
                    var c = Speaker();
                    if (c != null) c.Say(CompanionDef.Pick(c.Character.BenchLines), 4.5f);
                }
                if (t > 14f && !DialogueUI.Instance.IsOpen)
                {
                    benchSleep = true;
                    foreach (var c in UmaCompanionsPlugin.Instance.Companions)
                        if (c.gameObject.activeInHierarchy && c.CurrentLine == null) c.Say("Zzz...", 3f + Random.value * 4f);
                }
            }
            else
            {
                if (benchSleep)
                    foreach (var c in UmaCompanionsPlugin.Instance.Companions)
                        if (c.CurrentLine == "Zzz...") c.Say(null, 0f);
                benchSince = -1f; benchSleep = false;
            }

            // Voltou depois de morrer: alguém comemora quando ele puder se mexer de novo
            if (diedSinceRespawn && UmaCompanionsPlugin.HeroSettled() && UmaCompanionsPlugin.Instance.TimeInScene > 1.5f)
            {
                diedSinceRespawn = false;
                var c = Speaker();
                if (c != null) c.Say(CompanionDef.Pick(c.Character.ReviveLines), 4.5f);
            }
        }

        private void OnDamage()
        {
            var pd = PlayerData.instance;
            var c = Speaker();
            if (c == null || pd == null || pd.health <= 0) return;
            if (pd.health == 1 && !lowWarned)
            {
                lowWarned = true;
                c.Say(CompanionDef.Pick(c.Character.LowHealthLines), 4f);
                nextHurtLine = Time.time + 8f;
            }
            else if (Time.time >= nextHurtLine && Random.value < 0.5f)
            {
                c.Say(CompanionDef.Pick(c.Character.HurtLines), 2.5f);
                nextHurtLine = Time.time + 10f;
            }
        }

        private void OnDeath() { diedSinceRespawn = true; }

        // ---------- Comemoração de chefe derrotado ----------
        // Campos booleanos do PlayerData que marcam chefes vencidos. Lidos por reflexão a cada 0,5 s;
        // quando um passa de falso para verdadeiro durante o jogo, todo mundo comemora.
        private static System.Reflection.FieldInfo[] bossFields;
        private bool[] bossState;
        private object bossData;
        private float bossCheckAt;

        private static System.Reflection.FieldInfo[] BossFields()
        {
            if (bossFields != null) return bossFields;
            var list = new System.Collections.Generic.List<System.Reflection.FieldInfo>();
            var extra = new System.Collections.Generic.HashSet<string> { "killedTraitorLord", "killedBlackKnight", "killedHollowKnight",
                "killedFinalBoss", "killedGrimm", "killedNightmareGrimm", "killedGhostXero", "killedGhostAladar", "killedGhostHu",
                "killedGhostMarmu", "killedGhostNoEyes", "killedGhostMarkoth", "killedGhostGalien", "killedLobsterLancer", "killedBigFly" };
            foreach (var f in typeof(PlayerData).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
            {
                if (f.FieldType != typeof(bool)) continue;
                string n = f.Name;
                bool boss = (n.EndsWith("Defeated") || n.StartsWith("defeated")) && !n.StartsWith("newData") || extra.Contains(n);
                // portões e bloqueios com nome parecido não contam
                if (n.StartsWith("blocker") || n.Contains("Blockers")) boss = false;
                if (boss) list.Add(f);
            }
            bossFields = list.ToArray();
            UmaCompanionsPlugin.Log.LogDebug("Chefes observados: " + bossFields.Length);
            return bossFields;
        }

        private void BossWatch()
        {
            if (Time.time < bossCheckAt) return;
            bossCheckAt = Time.time + 0.5f;
            var pd = PlayerData.instance;
            if (pd == null) return;
            var fields = BossFields();
            // Save novo ou recarregado: só tira uma foto do estado, sem comemorar
            if (!ReferenceEquals(pd, bossData) || bossState == null)
            {
                bossData = pd;
                bossState = new bool[fields.Length];
                for (int i = 0; i < fields.Length; i++) bossState[i] = (bool)fields[i].GetValue(pd);
                return;
            }
            bool won = false;
            for (int i = 0; i < fields.Length; i++)
            {
                bool v = (bool)fields[i].GetValue(pd);
                if (v && !bossState[i]) { won = true; UmaCompanionsPlugin.Log.LogInfo("Chefe derrotado: " + fields[i].Name); }
                bossState[i] = v;
            }
            if (!won) return;
            PlayAs.Cheer(3f);
            float delay = 0f;
            foreach (var c in UmaCompanionsPlugin.Instance.Companions)
                if (c.gameObject.activeInHierarchy) { c.SayLater(CompanionDef.Pick(c.Character.VictoryLines), 4f, delay); delay += 1.6f; }
        }

        // Detector da Tachyon: ao entrar na região de uma Uma ainda perdida, avisa (uma vez por região e sessão)
        private void RegionDetector()
        {
            var plugin = UmaCompanionsPlugin.Instance;
            string scene = plugin.CurrentScene;
            if (scene != lastRegionScene)
            {
                lastRegionScene = scene;
                regionUma = null;
                if (plugin.Save != null && plugin.EnableLostUmas.Value && scene != null)
                    foreach (var u in UmaRoster.Lost)
                        if (scene.StartsWith(u.Region) && !plugin.Save.IsFound(u.Id) && regionsAnnounced.Add(u.Id))
                        {
                            regionUma = u;
                            regionLineAt = Time.time + 2.5f;
                        }
            }
            if (regionUma == null || Time.time < regionLineAt || !UmaCompanionsPlugin.HeroSettled()) return;
            var t = plugin.Tachyon;
            var speaker = t != null && t.gameObject.activeInHierarchy ? t : Speaker();
            if (speaker != null)
                speaker.Say(speaker == t ? "Bip... bip-bip-bip! Sinal fortíssimo! A " + regionUma.Name + " está nesta região!"
                                         : "Sinto alguém conhecido por aqui... será a " + regionUma.Name + "?", 5f);
            regionUma = null;
        }

        // Uma companheira visível, escolhida ao acaso
        private static Companion Speaker()
        {
            var list = UmaCompanionsPlugin.Instance.Companions;
            int n = 0;
            foreach (var c in list) if (c.gameObject.activeInHierarchy) n++;
            if (n == 0) return null;
            int pick = Random.Range(0, n);
            foreach (var c in list)
                if (c.gameObject.activeInHierarchy && pick-- == 0) return c;
            return null;
        }
    }
}
