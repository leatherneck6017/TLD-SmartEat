using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Il2Cpp;

namespace SmartEat
{
    // Mods/SmartEat/PreferredFoods.txt: one food per line, top line first
    internal static class PreferredFoods
    {
        internal const int None = int.MaxValue;

        private static readonly string path = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "SmartEat", "PreferredFoods.txt");
        // each line as (normalized text, exact gear name or null)
        private static readonly List<(string text, string gear)> entries = new List<(string, string)>();
        private static readonly Dictionary<string, int> cache = new Dictionary<string, int>();
        private static DateTime loadedTime;

        private const string Default =
@"# SMART EAT PREFERRED FOODS
#
# When USE PREFERRED FOODS is on in Mod Settings, food listed here is eaten before
# anything else. One food per line, and the top line is eaten first.
#
# - Use the name you see in game (Cured Meat) or the gear name (GEAR_CuredMeat).
# - Partial names are fine: cooked meat matches every cooked meat, cat tails matches
#   Cat Tail Stalk. Case, spaces and a plural s don't matter.
# - A full gear name starting with GEAR_ only matches that exact item.
# - Foods that match the same line count as equally preferred, and the other rules
#   (opened first, pick order) choose between them.
# - Lines starting with # are ignored, so put a # in front of a food to turn it off.
# - Changes apply the next time you press the eat key, no restart needed.
# - Delete this file to get the default list back.

Cooked meat
Cured meat
Cured fish
# Cooked Coho Salmon
# Cooked Lake Whitefish
# Cooked Rainbow Trout
# Cooked Smallmouth Bass
# Cooked Burbot
# Cooked Goldeye
# Cooked Red Irish Lord
# Beef Jerky
";

        internal static void EnsureFile()
        {
            if (!File.Exists(path)) File.WriteAllText(path, Default);
        }

        // reloads only when the file has changed since the last read
        internal static void Refresh()
        {
            EnsureFile();
            DateTime time = File.GetLastWriteTimeUtc(path);
            if (time == loadedTime) return;
            loadedTime = time;
            entries.Clear();
            cache.Clear();
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                string gear = line.StartsWith("GEAR_", StringComparison.OrdinalIgnoreCase) ? Utils.SanitizePrefabName(line) : null;
                string text = Normalize(line);
                if (text.Length > 0) entries.Add((text, gear));
            }
            MelonLoader.MelonLogger.Msg($"Loaded {entries.Count} preferred food(s) from PreferredFoods.txt");
        }

        // the first line that matches the food's gear name or in-game name
        internal static int Rank(GearItem gi)
        {
            string gear = Utils.SanitizePrefabName(gi.name);
            if (cache.TryGetValue(gear, out int rank)) return rank;
            string n = Normalize(gear), d = Normalize(gi.DisplayName);
            rank = None;
            for (int i = 0; i < entries.Count && rank == None; i++)
            {
                var e = entries[i];
                if (e.gear != null ? string.Equals(e.gear, gear, StringComparison.OrdinalIgnoreCase) : n.Contains(e.text) || d.Contains(e.text)) rank = i;
            }
            cache[gear] = rank;
            return rank;
        }

        // lowercase letters and digits only, no GEAR_ or (Clone), and no plural s
        private static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Trim();
            if (s.EndsWith("(Clone)", StringComparison.OrdinalIgnoreCase)) s = s.Substring(0, s.Length - 7);
            if (s.StartsWith("GEAR_", StringComparison.OrdinalIgnoreCase)) s = s.Substring(5);
            var sb = new StringBuilder();
            foreach (char c in s) if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            if (sb.Length > 3 && sb[sb.Length - 1] == 's') sb.Length--;
            return sb.ToString();
        }
    }
}
