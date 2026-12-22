using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BepInEx;
using UnityEngine;

namespace UmaCompanions
{
    // Progresso da história por slot de save: BepInEx/config/UmaCompanions/slot<N>.txt
    public class SaveData
    {
        private readonly Dictionary<string, string> kv = new Dictionary<string, string>();
        private string path;

        public static SaveData Load(int profile)
        {
            var s = new SaveData();
            string dir = Path.Combine(Paths.ConfigPath, "UmaCompanions");
            s.path = Path.Combine(dir, "slot" + profile + ".txt");
            try
            {
                if (File.Exists(s.path))
                    foreach (var line in File.ReadAllLines(s.path))
                    {
                        int i = line.IndexOf('=');
                        if (i > 0) s.kv[line.Substring(0, i)] = line.Substring(i + 1);
                    }
            }
            catch (Exception e) { UmaCompanionsPlugin.Log.LogWarning("Falha ao ler save: " + e.Message); }
            return s;
        }

        public void Write()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var lines = new List<string>();
                foreach (var p in kv) lines.Add(p.Key + "=" + p.Value);
                File.WriteAllLines(path, lines.ToArray());
            }
            catch (Exception e) { UmaCompanionsPlugin.Log.LogWarning("Falha ao gravar save: " + e.Message); }
        }

        private bool Flag(string k) { string v; return kv.TryGetValue(k, out v) && v == "1"; }
        private void SetFlag(string k, bool v) { kv[k] = v ? "1" : "0"; Write(); }

        public bool PrologueSeen { get { return Flag("prologue"); } set { SetFlag("prologue", value); } }
        public bool EpilogueSeen { get { return Flag("epilogue"); } set { SetFlag("epilogue", value); } }
        public bool Blessing { get { return Flag("blessing"); } set { SetFlag("blessing", value); } }

        public int LoreRead
        {
            get { string v; int n; return kv.TryGetValue("lore", out v) && int.TryParse(v, out n) ? n : 0; }
            set { kv["lore"] = value.ToString(); Write(); }
        }

        // Personagem do "Jogar como" deste slot ("" = Cavaleiro). Fica no save do slot para não passar de um save para outro.
        public string PlayAs
        {
            get { string v; return kv.TryGetValue("playas", out v) ? v : ""; }
            set { kv["playas"] = value ?? ""; Write(); }
        }

        public bool IsFound(string id) { return Flag("found_" + id); }
        public void SetFound(string id) { SetFlag("found_" + id, true); }

        public int FoundCount
        {
            get { int n = 0; foreach (var u in UmaRoster.Lost) if (IsFound(u.Id)) n++; return n; }
        }

        // Posição onde a Uma perdida está (cena + coordenadas)
        public bool TryGetSpot(string key, out string scene, out Vector2 pos)
        {
            scene = null; pos = Vector2.zero;
            string v;
            if (!kv.TryGetValue(key, out v)) return false;
            var parts = v.Split('|');
            if (parts.Length != 3) return false;
            float x, y;
            if (!float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out x)
                || !float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out y)) return false;
            scene = parts[0];
            pos = new Vector2(x, y);
            return true;
        }

        public void ClearSpot(string key)
        {
            if (kv.Remove(key)) Write();
        }

        public void SetSpot(string key, string scene, Vector2 pos)
        {
            kv[key] = scene + "|" + pos.x.ToString("0.###", CultureInfo.InvariantCulture) + "|" + pos.y.ToString("0.###", CultureInfo.InvariantCulture);
            Write();
        }
    }
}
