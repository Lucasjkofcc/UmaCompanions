using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    // Habilidade de cada Uma no "Jogar como", inspirada na personagem (estilo de corrida e jeito de ser).
    // Velocidade: SpeedFactor multiplica o BonusVelocidade da config (20 × 2 = +40%), então 0 continua desligando o bônus.
    // Pulo e dash nunca ficam piores que os do Cavaleiro, para nenhuma Uma travar em um lugar.
    public class Trait
    {
        public string Title, Text;
        public float SpeedFactor = 1f;      // × BonusVelocidade
        public float RampFactor;            // × BonusVelocidade a mais, correndo sem parar por RampSeconds
        public float RampSeconds = 1f;
        public float Jump = 1f, DashSpeed = 1f, DashCooldown = 1f;
    }

    public class Traits : MonoBehaviour
    {
        private static readonly Trait None = new Trait();
        private static readonly Dictionary<string, Trait> All = new Dictionary<string, Trait>
        {
            { "suzuka", new Trait { Title = "Fuga Silenciosa", Text = "A mais rápida. Acelera ainda mais correndo sem parar.",
                                    SpeedFactor = 2f, RampFactor = 1f, RampSeconds = 4f } },
            { "golshi", new Trait { Title = "Imprevisível", Text = "De vez em quando dispara... ou inverte os controles." } },
            { "spe", new Trait { Title = "Arrancada Final", Text = "Com 2 máscaras ou menos, corre muito mais." } },
            { "teio", new Trait { Title = "Teio Step", Text = "Passos leves: pula mais alto e recarrega o dash antes.",
                                  SpeedFactor = 1.25f, Jump = 1.1f, DashCooldown = 0.7f } },
            { "mcqueen", new Trait { Title = "Fôlego dos Mejiro", Text = "Começa devagar, embala na corrida e ganha ALMA correndo.",
                                     SpeedFactor = 0.5f, RampFactor = 1.25f, RampSeconds = 10f } },
            { "oguri", new Trait { Title = "Apetite Monstruoso", Text = "Concentrar cura 1 máscara extra.", SpeedFactor = 0.75f } },
            { "kitasan", new Trait { Title = "Corpo Resistente", Text = "Recupera 1 máscara depois de um golpe (a cada 60 s).", SpeedFactor = 1.25f } },
            { "tachyon", new Trait { Title = "Velocidade Superluminal", Text = "Dash mais veloz e com recarga menor.",
                                     SpeedFactor = 1.25f, DashSpeed = 1.25f, DashCooldown = 0.8f } },
            { "cafe", new Trait { Title = "A Amiga", Text = "Um espírito traz um pouco de ALMA a cada 12 s.", SpeedFactor = 0.75f } },
        };

        private const float SpeLowFactor = 1.5f;   // Special Week com pouca vida: × BonusVelocidade a mais
        private const float GolshiBoost = 1.6f;

        private static bool Enabled { get { return UmaCompanionsPlugin.Instance.EnableTraits.Value; } }

        // Habilidade da Uma controlada, ou null (Cavaleiro ou habilidades desligadas)
        public static Trait Current
        {
            get
            {
                Trait t;
                return Enabled && All.TryGetValue(PlayAs.CurrentId, out t) ? t : null;
            }
        }

        // Quantas vezes o BonusVelocidade vale agora
        public static float SpeedFactor
        {
            get
            {
                var t = Current;
                if (t == null) return 1f;
                float f = t.SpeedFactor + t.RampFactor * Mathf.Clamp01(runTime / t.RampSeconds);
                var pd = PlayerData.instance;
                if (PlayAs.CurrentId == "spe" && pd != null && pd.health <= 2) f += SpeLowFactor;
                return f;
            }
        }

        // Disparada da Gold Ship (1 = nenhuma)
        public static float BoostMult { get { return Current != null && chaos == Chaos.Boost ? GolshiBoost : 1f; } }

        private enum Chaos { None, Boost, Inverted }
        private static Chaos chaos;
        private static float runTime;

        private string id = "";
        private HeroController hero;
        private float stopTime, soulTimer, chaosTimer;
        private float focusUntil, kitasanReady, healAt = -1f;
        private int lastHealth;

        private void Update()
        {
            var h = UmaCompanionsPlugin.Hero;
            string now = Current != null ? PlayAs.CurrentId : "";
            if (h != hero || now != id)
            {
                RestoreHero();
                if (hero != null) hero.OnTakenDamage -= OnDamage;
                hero = h;
                id = now;
                if (hero != null)
                {
                    hero.OnTakenDamage += OnDamage;
                    ApplyHero(Current ?? None);
                }
                runTime = stopTime = soulTimer = 0f;
                healAt = -1f;
                focusUntil = 0f;
                lastHealth = int.MaxValue;
                chaos = Chaos.None;
                chaosTimer = Random.Range(10f, 20f);
            }

            bool control = hero != null && id != "" && UmaCompanionsPlugin.InGameplay() && !GameManager.instance.isPaused
                           && !Companion.AtBench && UmaCompanionsPlugin.Speed.Controllable(hero);
            if (control)
            {
                TrackRun();
                if (id == "golshi") TickGolshi();
                else if (id == "cafe") TickSoul(12f);
                else if (id == "mcqueen" && stopTime == 0f) TickSoul(8f);
            }
            if (hero != null && id != "" && UmaCompanionsPlugin.InGameplay()) TickHealth();
            // Fora do controle do jogador (pausa, inventário, cena, banco) os comandos voltam ao normal
            SetInverted(control && chaos == Chaos.Inverted);
        }

        // Tempo correndo sem parar; virar de lado ou uma parada curtinha não zera
        private void TrackRun()
        {
            var body = hero.GetComponent<Rigidbody2D>();
            if (body != null && Mathf.Abs(body.linearVelocity.x) > 4f) { runTime += Time.deltaTime; stopTime = 0f; }
            else if ((stopTime += Time.deltaTime) > 0.3f) runTime = 0f;
        }

        private void TickSoul(float every)
        {
            soulTimer += Time.deltaTime;
            if (soulTimer < every) return;
            soulTimer = 0f;
            hero.AddMPCharge(11);
        }

        private void TickGolshi()
        {
            chaosTimer -= Time.deltaTime;
            if (chaosTimer > 0f) return;
            if (chaos != Chaos.None)
            {
                if (chaos == Chaos.Inverted) DialogueUI.Instance.Toast("Gold Ship: Pronto, passou! ...Eu acho.", 2f);
                chaos = Chaos.None;
                chaosTimer = Random.Range(12f, 25f);
                return;
            }
            if (!UmaCompanionsPlugin.HeroSettled()) return; // só começa com os pés no chão
            if (Random.value < 0.6f || !UmaCompanionsPlugin.Instance.GolshiInverts.Value)
            {
                chaos = Chaos.Boost;
                chaosTimer = 5f;
                DialogueUI.Instance.Toast("Gold Ship: LARGADAAAA! (Disparada!)", 2.5f);
            }
            else
            {
                chaos = Chaos.Inverted;
                chaosTimer = 3f;
                DialogueUI.Instance.Toast("Gold Ship: Ué, qual lado é a direita mesmo? (Controles invertidos!)", 3f);
            }
        }

        private void TickHealth()
        {
            var pd = PlayerData.instance;
            if (pd == null) return;
            if (hero.cState.focusing) focusUntil = Time.time + 0.5f;
            if (id == "oguri" && pd.health > lastHealth && Time.time < focusUntil) Heal(pd);
            if (healAt > 0f && Time.time >= healAt)
            {
                healAt = -1f;
                if (Heal(pd))
                {
                    kitasanReady = Time.time + 60f;
                    DialogueUI.Instance.Toast("Kitasan Black: Isso não foi nada! (+1 máscara)", 2.5f);
                }
            }
            lastHealth = pd.health;
        }

        private bool Heal(PlayerData pd)
        {
            if (pd.health <= 0 || pd.health >= pd.maxHealth) return false;
            hero.AddHealth(1);
            return true;
        }

        private void OnDamage()
        {
            if (id == "kitasan" && Time.time >= kitasanReady && healAt < 0f) healAt = Time.time + 1.5f;
        }

        // ---------- Pulo e dash ----------
        private float jump, dash, dashSharp, cooldown, cooldownCh;
        private bool applied;

        private void ApplyHero(Trait t)
        {
            jump = hero.JUMP_SPEED; dash = hero.DASH_SPEED; dashSharp = hero.DASH_SPEED_SHARP;
            cooldown = hero.DASH_COOLDOWN; cooldownCh = hero.DASH_COOLDOWN_CH;
            applied = true;
            hero.JUMP_SPEED = jump * t.Jump;
            hero.DASH_SPEED = dash * t.DashSpeed;
            hero.DASH_SPEED_SHARP = dashSharp * t.DashSpeed;
            hero.DASH_COOLDOWN = cooldown * t.DashCooldown;
            hero.DASH_COOLDOWN_CH = cooldownCh * t.DashCooldown;
        }

        private void RestoreHero()
        {
            if (applied && hero != null)
            {
                hero.JUMP_SPEED = jump; hero.DASH_SPEED = dash; hero.DASH_SPEED_SHARP = dashSharp;
                hero.DASH_COOLDOWN = cooldown; hero.DASH_COOLDOWN_CH = cooldownCh;
            }
            applied = false;
        }

        // ---------- Controles invertidos ----------
        // O movimento lê moveVector, mas o dash e a parede leem left/right direto: inverte os dois.
        // Só troca as referências em memória; as teclas configuradas não mudam.
        private HeroActions invertedActions;

        private void SetInverted(bool on)
        {
            var ih = InputHandler.Instance;
            var a = ih != null ? ih.inputActions : null;
            if (invertedActions != null && (!on || a != invertedActions)) { Flip(invertedActions); invertedActions = null; }
            if (on && a != null && invertedActions == null) { Flip(a); invertedActions = a; }
        }

        private static void Flip(HeroActions a)
        {
            var l = a.left; a.left = a.right; a.right = l;
            a.moveVector.InvertXAxis = !a.moveVector.InvertXAxis;
        }

        private void OnDisable()
        {
            SetInverted(false);
            RestoreHero();
            if (hero != null) hero.OnTakenDamage -= OnDamage;
            hero = null;
        }
    }
}
