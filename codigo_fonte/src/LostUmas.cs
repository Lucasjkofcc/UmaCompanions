using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    // Coloca as Umas perdidas nas suas regiões e, depois de encontradas, no acampamento em Dirtmouth.
    public class LostUmas : MonoBehaviour
    {
        public static LostUmas Instance;
        public const string TownScene = "Town";

        private readonly List<UmaNpc> spawned = new List<UmaNpc>();
        private readonly HashSet<string> handled = new HashSet<string>();
        private string scene;

        private void Awake() { Instance = this; }

        public void OnSceneChanged(string newScene)
        {
            foreach (var n in spawned) if (n != null) Destroy(n.gameObject);
            spawned.Clear();
            handled.Clear();
            scene = newScene;
        }

        private void Update()
        {
            var plugin = UmaCompanionsPlugin.Instance;
            var save = plugin.Save;
            if (save == null || scene == null || !UmaCompanionsPlugin.InGameplay()) return;

            int idx = 0;
            foreach (var u in UmaRoster.Lost)
            {
                idx++;
                if (handled.Contains(u.Id)) continue;
                bool found = save.IsFound(u.Id);
                string key = (found ? "town_" : "spot_") + u.Id;

                string spotScene; Vector2 pos;
                if (save.TryGetSpot(key, out spotScene, out pos))
                {
                    handled.Add(u.Id);
                    if (spotScene == scene) Spawn(u, pos);
                    continue;
                }

                bool wantsHere = found ? scene == TownScene : scene.StartsWith(u.Region);
                if (!wantsHere) { handled.Add(u.Id); continue; }

                // Espera o Cavaleiro pousar na sala para escolher um lugar no chão perto dele
                if (plugin.TimeInScene < 1f || !UmaCompanionsPlugin.HeroSettled()) continue;
                float start = found ? 2.5f + 1.7f * (idx - 1) : 4f;
                if (TryFindSpot(start, out pos))
                {
                    save.SetSpot(key, scene, pos);
                    Spawn(u, pos);
                }
                handled.Add(u.Id); // se não achou chão, tenta de novo em outra sala
            }
        }

        private static bool TryFindSpot(float start, out Vector2 spot)
        {
            var h = UmaCompanionsPlugin.Hero;
            spot = Vector2.zero;
            Vector2 hp = h.transform.position;
            float feet = UmaCompanionsPlugin.HeroFeet();
            float facing = h.cState.facingRight ? 1f : -1f;
            foreach (float dir in new[] { facing, -facing })
                foreach (float extra in new[] { 0f, 1f, -1f, 2f, 3f })
                {
                    float d = start + extra;
                    if (d < 1.5f) continue;
                    float x = hp.x + dir * d;
                    if (PixelArt.Blocked(hp, new Vector2(x, hp.y))) continue;
                    float gy;
                    if (PixelArt.FindGround(new Vector2(x, hp.y + 0.5f), 3f, out gy) && Mathf.Abs(gy - feet) < 1.2f)
                    {
                        spot = new Vector2(x, gy);
                        return true;
                    }
                }
            return false;
        }

        private void Spawn(LostUma u, Vector2 pos)
        {
            var go = new GameObject("LostUma_" + u.Id);
            go.transform.SetParent(transform, false);
            var npc = go.AddComponent<UmaNpc>();
            npc.Init(u, pos);
            spawned.Add(npc);
        }

        public IEnumerable<UmaNpc> Spawned { get { return spawned; } }

        public void DrawGUI(DialogueUI ui)
        {
            foreach (var n in spawned) if (n != null) n.DrawGUI(ui);
        }

        internal static void MarkFound(LostUma u)
        {
            var plugin = UmaCompanionsPlugin.Instance;
            var save = plugin.Save;
            if (save.IsFound(u.Id)) return;
            save.SetFound(u.Id);
            var h = UmaCompanionsPlugin.Hero;
            if (h != null) { h.AddGeo(100); h.AddMPCharge(33); }
            PlayAs.Cheer(2.5f);
            DialogueUI.Instance.Toast("Umamusume encontrada: " + u.Name + "  (" + save.FoundCount + "/" + UmaRoster.Lost.Count + ")  +100 Geo", 5f);
            if (plugin.Urara != null) plugin.Urara.Say(save.FoundCount == UmaRoster.Lost.Count ? "TODO MUNDO! Achamos todo mundo! Vamos falar com a Tachyon!" : "Mais uma! Urara~!", 3f);
        }
    }

    // NPC parado: uma Uma perdida (ou no acampamento)
    public class UmaNpc : MonoBehaviour
    {
        public LostUma Data;
        private SpriteRenderer sr;
        private string line;
        private float lineUntil;
        private bool near;
        private float phase;
        private SpriteSet set;

        public void Init(LostUma u, Vector2 pos)
        {
            Data = u;
            var h = UmaCompanionsPlugin.Hero;
            float z = h != null ? h.transform.position.z + 0.02f : 0.02f;
            transform.position = new Vector3(pos.x, pos.y, z);
            var child = new GameObject("Sprite");
            child.transform.SetParent(transform, false);
            sr = child.AddComponent<SpriteRenderer>();
            set = PixelArt.LoadSet(u.Id);
            sr.sprite = set != null ? set.Idle[0] : PixelArt.Build(u.Look.Frame(false), u.Look.Palette());
            sr.sortingOrder = 4;
            phase = Random.value * 10f;
        }

        private bool Found { get { return UmaCompanionsPlugin.Instance.Save.IsFound(Data.Id); } }

        private void Update()
        {
            var hero = UmaCompanionsPlugin.Hero;
            if (hero == null) return;
            Vector3 hp = hero.transform.position;
            sr.flipX = hp.x < transform.position.x;
            // respirar / balançar
            if (set != null && set.Idle.Length > 1) sr.sprite = set.Frame(false, Time.time + phase, 4f);
            float bob = set != null && set.Idle.Length > 1 ? 0f : Found ? Mathf.Abs(Mathf.Sin(Time.time * 2.2f + phase)) * 0.04f : Mathf.Sin(Time.time * 1.5f + phase) * 0.02f;
            sr.transform.localPosition = new Vector3(0, bob, 0);

            near = DialogueUI.InTalkRange(hp, transform.position) && DialogueUI.ClosestTalker(hp) == (object)this;
            var dlg = DialogueUI.Instance;
            if (near && !dlg.IsOpen && hero.acceptingInput && !DialogueUI.GamePromptNearby && DialogueUI.UpPressed())
            {
                if (!Found)
                {
                    var u = Data;
                    dlg.Show(u.Meet, () => LostUmas.MarkFound(u));
                }
                else
                {
                    line = Data.Camp[Random.Range(0, Data.Camp.Length)];
                    lineUntil = Time.time + 4f;
                }
            }
            if (line != null && Time.time > lineUntil) line = null;
        }

        public void DrawGUI(DialogueUI ui)
        {
            if (ui.IsOpen) return;
            Vector3 top = transform.position + Vector3.up * 1.9f;
            if (line != null) ui.DrawBubble(top, Data.Name + ": " + line);
            else if (near && !DialogueUI.GamePromptNearby) ui.DrawPrompt(top, Found ? "[Cima] Conversar com " + Data.Name : "[Cima] ???  (uma Umamusume perdida!)", Data.Color);
        }
    }
}
