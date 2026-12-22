using UnityEngine;

namespace UmaCompanions
{
    // Companheira que segue o Cavaleiro (Tachyon e Urara)
    public class Companion : MonoBehaviour
    {
        public CompanionDef Character;
        private float followDistance;
        private SpriteRenderer sr;
        private SpriteSet frames;
        private float animTime;
        private float vx;
        private float lineUntil;
        private float cooldownUntil;
        private float idleChatAt;
        private bool snapNext = true;
        private float blockedTime;
        private Sprite[] sitFrames, jumpFrames, fallFrames;
        private bool posesLoaded;
        private float vy;
        private float lastGround; // chão onde ela pisou por último

        // Há chão perto da altura dos pés do Cavaleiro (degraus pequenos contam) nesta coluna?
        private static bool GroundNear(float x, float fromY, float feet)
        {
            float g;
            return PixelArt.FindGround(new Vector2(x, fromY), 3f, out g) && Mathf.Abs(g - feet) < 0.8f;
        }

        public static bool AtBench
        {
            get { try { var pd = PlayerData.instance; return pd != null && pd.atBench; } catch { return false; } }
        }

        public string CurrentLine { get; private set; }
        public bool PlayerNear { get; private set; }
        // Escondida porque é a personagem que o jogador está controlando
        public bool Hidden { get { return Character.Id == PlayAs.CurrentId; } }
        public bool Ready { get { return Time.time >= cooldownUntil; } }

        public static Companion Create(Transform parent, CompanionDef def, float followDistance)
        {
            var go = new GameObject("Uma_" + def.Name);
            go.transform.SetParent(parent, false);
            var c = go.AddComponent<Companion>();
            c.Character = def;
            c.followDistance = followDistance;
            var child = new GameObject("Sprite");
            child.transform.SetParent(go.transform, false);
            c.sr = child.AddComponent<SpriteRenderer>();
            c.frames = PixelArt.LoadSet(def.Id);
            if (c.frames == null)
            {
                var a = PixelArt.Build(def.FrameA, def.Palette);
                c.frames = new SpriteSet { Idle = new[] { a }, Run = new[] { a, PixelArt.Build(def.FrameB, def.Palette) } };
            }
            c.sr.sprite = c.frames.Idle[0];
            c.sr.sortingOrder = 5;
            c.idleChatAt = Time.time + Random.Range(20f, 40f);
            return c;
        }

        public void OnSceneChanged() { snapNext = true; CurrentLine = null; }

        public void Say(string line, float seconds = 4f) { CurrentLine = line; lineUntil = Time.time + seconds; }

        // Fala depois de um atraso (para várias não falarem ao mesmo tempo)
        private string pendingLine;
        private float pendingAt, pendingSeconds;
        public void SayLater(string line, float seconds, float delay)
        {
            if (delay <= 0f) { Say(line, seconds); return; }
            pendingLine = line; pendingSeconds = seconds; pendingAt = Time.time + delay;
        }

        private void Update()
        {
            var hero = UmaCompanionsPlugin.Hero;
            if (hero == null) return;

            Vector3 hp = hero.transform.position;
            float feet = UmaCompanionsPlugin.HeroFeet();
            float targetX = hp.x + (hero.cState.facingRight ? -followDistance : followDistance);

            // Não atravessar paredes: o alvo fica antes da primeira parede entre o Cavaleiro e ele
            float chest = feet + 0.9f;
            var wall = Physics2D.Linecast(new Vector2(hp.x, chest), new Vector2(targetX, chest), PixelArt.TerrainMask);
            if (wall.collider != null) targetX = wall.point.x + (targetX > hp.x ? -0.35f : 0.35f);

            // Não pular em buracos: com o Cavaleiro no chão, se o lugar dela fica sobre um vão ou desnível grande,
            // volta em direção a ele até achar chão no mesmo nível (para na beirada). Se ele descer, ela desce junto.
            if (hero.cState.onGround && !GroundNear(targetX, hp.y + 0.2f, feet))
            {
                float dir = hp.x > targetX ? 1f : -1f;
                float best = hp.x;
                for (float x = targetX + dir * 0.25f; (hp.x - x) * dir > 0f; x += dir * 0.25f)
                    if (GroundNear(x, hp.y + 0.2f, feet)) { best = x; break; }
                targetX = best;
            }

            Vector3 pos = transform.position;
            float groundY;
            bool hasGround = PixelArt.FindGround(new Vector2(targetX, hp.y + 0.2f), 8f, out groundY) && groundY > feet - 4f;
            if (!hasGround) groundY = hero.cState.onGround || snapNext ? feet : lastGround;
            // Com o Cavaleiro no ar, só desce; para subir, espera ele pousar (não pula em plataformas que ele só sobrevoou)
            if (!snapNext && !hero.cState.onGround && groundY > lastGround + 0.25f) groundY = lastGround;

            // Longe demais, ou com parede entre ela e o Cavaleiro: reaparece ao lado dele
            bool cutOff = !snapNext && hero.cState.onGround && PixelArt.Blocked(new Vector2(pos.x, pos.y + 0.9f), new Vector2(hp.x, chest));
            if (cutOff) blockedTime += Time.deltaTime; else blockedTime = 0f;
            if (snapNext || Vector2.Distance(pos, hp) > 18f || blockedTime > 0.4f)
            {
                pos = new Vector3(targetX, groundY, hp.z + 0.01f);
                vx = 0; vy = 0; snapNext = false; blockedTime = 0f; lastGround = groundY;
            }

            float dx = targetX - pos.x;
            // Acompanha o Cavaleiro mesmo com buff, Bênção ou bônus de Uma
            float maxSpeed = Character.RunSpeed * Mathf.Max(1f, UmaCompanionsPlugin.Speed.Multiplier * 1.1f);
            float desired = Mathf.Abs(dx) < 0.15f ? 0f : Mathf.Clamp(dx * 4f, -maxSpeed, maxSpeed);
            vx = Mathf.MoveTowards(vx, desired, 40f * Time.deltaTime);
            pos.x += vx * Time.deltaTime;
            // Subidas: salto com velocidade própria; descidas: queda com gravidade. Degraus pequenos: acompanha direto.
            float dy = groundY - pos.y;
            if (Mathf.Abs(dy) < 0.25f && vy <= 0f) { pos.y = Mathf.MoveTowards(pos.y, groundY, 6f * Time.deltaTime); vy = 0f; }
            else
            {
                if (dy > 0.25f && vy <= 0f) vy = Mathf.Sqrt(2f * 40f * (dy + 0.4f)); // pula até um pouco acima do degrau
                vy -= 40f * Time.deltaTime;
                pos.y += vy * Time.deltaTime;
                if (vy < 0f && pos.y <= groundY) { pos.y = groundY; vy = 0f; }
            }
            if (vy == 0f) lastGround = pos.y;
            pos.z = hp.z + 0.01f;
            transform.position = pos;

            bool facingRight = Mathf.Abs(vx) > 0.3f ? vx > 0 : hp.x > pos.x;
            sr.flipX = !facingRight;

            bool running = Mathf.Abs(vx) > 0.5f;
            animTime += Time.deltaTime * (running ? Mathf.Clamp(Mathf.Abs(vx) / 7f, 0.6f, 1.6f) : 1f);
            sr.sprite = frames.Frame(running, animTime, 5f, frames.Run.Length > 2 ? 12f : 8f);
            // Poses extras do Party Dash (se a personagem tiver): no ar e sentada no banco
            if (!posesLoaded)
            {
                posesLoaded = true;
                var set = PlayAs.LoadFrames(Character.Id, UmaCompanionsPlugin.Instance.SpriteHeight.Value);
                if (set != null)
                {
                    set.TryGetValue("sit", out sitFrames);
                    set.TryGetValue("jump", out jumpFrames);
                    set.TryGetValue("fall", out fallFrames);
                }
            }
            bool airborne = vy != 0f;
            if (airborne)
            {
                var air = vy > 0f ? jumpFrames : fallFrames;
                if (air != null) sr.sprite = air[0];
            }
            else if (AtBench && !running && sitFrames != null) sr.sprite = sitFrames[0];
            float hop = running && !airborne && frames.Run.Length <= 2 ? Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.08f * Character.Bounciness : 0f;
            sr.transform.localPosition = new Vector3(0f, hop, 0f);

            PlayerNear = DialogueUI.InTalkRange(hp, pos) && DialogueUI.ClosestTalker(hp) == (object)this;
            var dlg = DialogueUI.Instance;
            if (PlayerNear && !dlg.IsOpen && hero.acceptingInput && !DialogueUI.GamePromptNearby && DialogueUI.UpPressed())
            {
                // Primeiro a história (diário), depois os efeitos
                if (!Story.TryCompanionStory(this) && Ready)
                {
                    cooldownUntil = Time.time + UmaCompanionsPlugin.Instance.TalkCooldown.Value;
                    Say(Character.Interact(hero), 4.5f);
                }
            }

            if (Time.time > idleChatAt)
            {
                idleChatAt = Time.time + Random.Range(25f, 50f);
                if (CurrentLine == null && !dlg.IsOpen && !AnyoneTalking()) Say(Character.IdleLine(), 3.5f);
            }
            if (pendingLine != null && Time.time >= pendingAt) { Say(pendingLine, pendingSeconds); pendingLine = null; }
            if (CurrentLine != null && Time.time > lineUntil) CurrentLine = null;
        }

        private static bool AnyoneTalking()
        {
            foreach (var c in UmaCompanionsPlugin.Instance.Companions)
                if (c != null && c.gameObject.activeInHierarchy && c.CurrentLine != null) return true;
            return false;
        }

        public void DrawGUI(DialogueUI ui)
        {
            if (!gameObject.activeInHierarchy || ui.IsOpen) return;
            Vector3 top = transform.position + Vector3.up * 1.9f;
            if (CurrentLine != null) ui.DrawBubble(top, Character.Name + ": " + CurrentLine);
            else if (PlayerNear && !DialogueUI.GamePromptNearby)
            {
                string txt = Story.CompanionHasStory(this) ? "[Cima] " + Character.Name + " quer te contar algo!"
                           : Ready ? "[Cima] Conversar com " + Character.Name
                           : Character.Name + " (descansando...)";
                ui.DrawPrompt(top, txt, Character.Accent);
            }
        }
    }
}
