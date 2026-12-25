using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using DunGen;
using DunGen.Graph;

namespace NoDeadlyJumpsMod
{
    /// <summary>Which interior tiles are taken out, and taking them out. A tile is taken out of every tile list a
    /// layout (DungeonFlow) uses, just before the game builds that layout, so DunGen picks another tile of the same
    /// list in its place. Each list is put back as it was first, so changing the settings works from the next moon.
    /// A list is never emptied: if every tile in it would go, it's left alone and the log says so.</summary>
    internal static class Tiles
    {
        /// <summary>The tiles a survey of every interior in our test pack found with a drop that kills (26 m or more, or a
        /// kill zone) or a gap you have to jump (2026-12-09). On = taken out by default.</summary>
        internal static readonly (string name, string interior, string drop, bool on)[] Known =
        {
            ("BottomlessPlusHallway", "Liminal Pools", "deepest drop 20 m, with a kill zone", true),
            ("CatwalkTile2x1Split", "Facility", "deepest drop 24 m, with a kill zone; 39 spots where you have to jump a gap", true),
            ("DoublePoolsRoom", "Liminal Pools", "deepest drop 10 m, with a kill zone", true),
            ("Egypt_Corridor_LavaParkour", "Tomb (Egypt)", "deepest drop 4 m, with a kill zone; 11 spots where you have to jump a gap", true),
            ("Inverse", "Liminal Pools", "deepest drop 20 m, with a kill zone", true),
            ("NewAppTile", "Liminal Pools", "deepest drop 25 m, with a kill zone", true),
            ("TheBiggestOne", "Liminal Pools", "deepest drop 10 m, with a kill zone", true),
            ("LargeForkTileB", "Facility", "deepest drop 25 m, with a kill zone; 124 spots where you have to jump a gap", false),
            ("CatwalkTile2x1", "Facility", "deepest drop 24 m, with a kill zone; 2 spots where you have to jump a gap", false),
            ("StairHoleTile", "Facility", "deepest drop 39 m, with a kill zone; 25 spots where you have to jump a gap", false),
            ("SmallStairTile", "Facility", "deepest drop 27 m, with a kill zone; 7 spots where you have to jump a gap", false),
            ("4x4BigStairTile", "Facility", "deepest drop 16 m, with a kill zone", false),
            ("MineshaftStartTile", "Mineshaft", "deepest drop 48 m, with a kill zone; 8 spots where you have to jump a gap", false),
            ("SCPHall_HC", "SCP Foundation", "deepest drop 22 m, with a kill zone; 27 spots where you have to jump a gap", false),
            ("SCP_3Way_HC", "SCP Foundation", "deepest drop 19 m, with a kill zone; 26 spots where you have to jump a gap", false),
            ("SCP_HC_Nuclear", "SCP Foundation", "deepest drop 6 m, with a kill zone; 11 spots where you have to jump a gap", false),
            ("spiralRoomContainer", "Liminal Pools", "deepest drop 20 m, with a kill zone; 10 spots where you have to jump a gap", false),
            ("CircleGuyManTile", "Liminal Pools", "deepest drop 16 m, with a kill zone; 4 spots where you have to jump a gap", false),
            ("Egypt_Corridor_Parkour", "Tomb (Egypt)", "deepest drop 3 m, with a kill zone; 5 spots where you have to jump a gap", false),
            ("Egypt_RuinedRoom_Small", "Tomb (Egypt)", "deepest drop 3 m, with a kill zone; 8 spots where you have to jump a gap", false),
            ("Egypt_RuinedRoom_Medium", "Tomb (Egypt)", "deepest drop 3 m, with a kill zone; 8 spots where you have to jump a gap", false),
            ("VAEgypt_RuinedRoom_Small", "Tomb (Egypt)", "deepest drop 3 m, with a kill zone; 8 spots where you have to jump a gap", false),
            ("VAEgypt_RuinedRoom_Medium", "Tomb (Egypt)", "deepest drop 3 m, with a kill zone; 8 spots where you have to jump a gap", false),
            ("Apparatus room", "Site-112", "deepest drop 12 m, with a kill zone", false),
            ("Catwalky", "Liminal House", "deepest drop 14 m, with a kill zone", false),
            // Bozoros' circus interior (CircusFacilityFlow, LethalMatt-Bozoros), read from its bundle 2026-12-12 after the owner's play night
            // ("there's a jumping pit on bozoros that probably needs removing?", a player died "Slipped and fell"): the Facility's stair and
            // catwalk tiles re-dressed, each with a kill zone. Taking out the two that are on still leaves every one of its tile lists with tiles.
            ("Circus_StairHoleTile", "Bozoros circus", "the stairwell pit, kill zone about 33 m down", true),
            ("Circus_CatwalkTile2x1Split", "Bozoros circus", "catwalk over a drop with a gap, kill zone below", true),
            ("Circus_SmallStairTile", "Bozoros circus", "small stairwell over a drop, kill zone about 23 m down", false),
            ("Circus_CatwalkTile2x1", "Bozoros circus", "catwalk over a drop, kill zone below", false),
            ("Circus_4x4BigStairTile", "Bozoros circus", "big stair room over a drop, kill zone about 12 m down", false),
        };

        internal const string Section = "Tiles";
        static readonly char[] ListSeparators = { ',', ';', '\n' };
        static readonly Dictionary<string, ConfigEntry<bool>> switches = new Dictionary<string, ConfigEntry<bool>>();
        static readonly Dictionary<TileSet, List<GameObjectChance>> originals = new Dictionary<TileSet, List<GameObjectChance>>();
        static readonly HashSet<DungeonFlow> listed = new HashSet<DungeonFlow>();

        internal static void Bind(ConfigFile cfg)
        {
            foreach (var t in Known)
                switches[t.name] = cfg.Bind(Section, t.name, t.on,
                    $"{t.interior}: {t.drop}. True = take this tile out (another tile of the same interior is built in its place). " +
                    $"Pictures of it: the settings page linked in the README. Only the host's setting counts.");
        }

        internal static IEnumerable<string> LiveKeys() => Known.Select(t => Section + "/" + t.name);

        /// <summary>Case, spaces, underscores and a "(Clone)" ending don't matter.</summary>
        internal static string Norm(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("(Clone)", "");
            return new string(s.Where(c => !char.IsWhiteSpace(c) && c != '_' && c != '-').ToArray()).ToLowerInvariant();
        }

        /// <summary>This copy's own list from its settings (the host sends it to everyone else, see <see cref="Sync"/>).</summary>
        internal static List<string> OwnList()
        {
            if (!Plugin.On) return new List<string>();
            var names = Known.Where(t => switches.TryGetValue(t.name, out var e) && e.Value).Select(t => t.name).ToList();
            foreach (var extra in (Plugin.AlsoRemove?.Value ?? "").Split(ListSeparators, StringSplitOptions.RemoveEmptyEntries))
                if (extra.Trim().Length > 0) names.Add(extra.Trim());
            return names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        static IEnumerable<TileSet> Sets(DungeonFlow flow)
        {
            var sets = new List<TileSet>();
            try { sets.AddRange(flow.GetUsedTileSets()); } catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read the tile lists of {flow.name}: {e.Message}"); }
            foreach (var r in flow.TileInjectionRules ?? new List<TileInjectionRule>()) if (r?.TileSet != null) sets.Add(r.TileSet);
            return sets.Where(s => s != null && s.TileWeights != null).Distinct();
        }

        /// <summary>Puts every tile list of the layout back as it was, then takes the listed tiles out. Returns what was taken out.</summary>
        internal static List<string> Apply(DungeonFlow flow, IEnumerable<string> names)
        {
            var remove = new HashSet<string>(names.Select(Norm).Where(n => n.Length > 0));
            var gone = new List<string>();
            if (flow == null) return gone;
            var sets = Sets(flow).ToList();
            if (listed.Add(flow))   // once per layout: the names people can type in AlsoRemove
                Plugin.Log.LogInfo($"Tiles in {flow.name}: " + string.Join(", ", sets.SelectMany(s => s.TileWeights.Weights).Where(w => w?.Value != null)
                    .Select(w => w.Value.name).Distinct().OrderBy(n => n, StringComparer.OrdinalIgnoreCase)));
            foreach (var set in sets)
            {
                if (!originals.TryGetValue(set, out var orig)) originals[set] = orig = new List<GameObjectChance>(set.TileWeights.Weights);
                var keep = orig.Where(w => w?.Value == null || !remove.Contains(Norm(w.Value.name))).ToList();
                var out_ = orig.Where(w => w?.Value != null && remove.Contains(Norm(w.Value.name))).Select(w => w.Value.name).ToList();
                if (out_.Count > 0 && !keep.Any(w => w?.Value != null))
                {
                    Plugin.Log.LogWarning($"{flow.name}: tile list {set.name} has only {string.Join(", ", out_)}, so it's left as it is (taking them out would leave the interior nothing to build there).");
                    keep = orig;
                    out_.Clear();
                }
                set.TileWeights.Weights = keep;
                gone.AddRange(out_);
            }
            return gone.Distinct().ToList();
        }

        /// <summary>Is a tile with this name in any of the layout's lists right now? (for the game test)</summary>
        internal static bool Offered(DungeonFlow flow, string name) =>
            Sets(flow).Any(s => s.TileWeights.Weights.Any(w => w?.Value != null && Norm(w.Value.name) == Norm(name)));
    }
}
