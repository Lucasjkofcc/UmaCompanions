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

        public string CurrentLine { get; private set; }
        public bool PlayerNear { get; private set; }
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

        private void Update()
        {
            var hero = UmaCompanionsPlugin.Hero;
            if (hero == null) return;

            Vector3 hp = hero.transform.position;
            float feet = hp.y - 0.65f;
            float targetX = hp.x + (hero.cState.facingRight ? -followDistance : followDistance);

            float groundY;
            if (!PixelArt.FindGround(new Vector2(targetX, hp.y + 0.2f), 8f, out groundY) || Mathf.Abs(groundY - feet) > 4f)
                groundY = feet;

            Vector3 pos = transform.position;
            if (snapNext || Vector2.Distance(pos, hp) > 18f)
            {
                pos = new Vector3(targetX, groundY, hp.z + 0.01f);
                vx = 0; snapNext = false;
            }

            float dx = targetX - pos.x;
            float maxSpeed = Character.RunSpeed * (UmaCompanionsPlugin.Speed.BuffActive ? 1.6f : 1f);
            float desired = Mathf.Abs(dx) < 0.15f ? 0f : Mathf.Clamp(dx * 4f, -maxSpeed, maxSpeed);
            vx = Mathf.MoveTowards(vx, desired, 40f * Time.deltaTime);
            pos.x += vx * Time.deltaTime;
            pos.y += (groundY - pos.y) * Mathf.Min(1f, 10f * Time.deltaTime);
            pos.z = hp.z + 0.01f;
            transform.position = pos;

            bool facingRight = Mathf.Abs(vx) > 0.3f ? vx > 0 : hp.x > pos.x;
            sr.flipX = !facingRight;

            bool running = Mathf.Abs(vx) > 0.5f;
            animTime += Time.deltaTime * (running ? Mathf.Clamp(Mathf.Abs(vx) / 7f, 0.6f, 1.6f) : 1f);
            sr.sprite = frames.Frame(running, animTime, 5f, frames.Run.Length > 2 ? 12f : 8f);
            float hop = running && frames.Run.Length <= 2 ? Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.08f * Character.Bounciness : 0f;
            sr.transform.localPosition = new Vector3(0f, hop, 0f);

            PlayerNear = Mathf.Abs(hp.x - pos.x) < 1.6f && Mathf.Abs(feet - pos.y) < 1.5f;
            var dlg = DialogueUI.Instance;
            if (PlayerNear && !dlg.IsOpen && hero.acceptingInput && DialogueUI.UpPressed())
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
                if (CurrentLine == null && !dlg.IsOpen) Say(Character.IdleLine(), 3.5f);
            }
            if (CurrentLine != null && Time.time > lineUntil) CurrentLine = null;
        }

        public void DrawGUI(DialogueUI ui)
        {
            if (!gameObject.activeInHierarchy || ui.IsOpen) return;
            Vector3 top = transform.position + Vector3.up * 1.9f;
            if (CurrentLine != null) ui.DrawBubble(top, Character.Name + ": " + CurrentLine);
            else if (PlayerNear)
            {
                string txt = Story.CompanionHasStory(this) ? "[Cima] " + Character.Name + " quer te contar algo!"
                           : Ready ? "[Cima] Conversar com " + Character.Name
                           : Character.Name + " (descansando...)";
                ui.DrawPrompt(top, txt, Character.Accent);
            }
        }
    }
}
