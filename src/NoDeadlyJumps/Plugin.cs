using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using DunGen;
using HarmonyLib;

namespace NoDeadlyJumpsMod
{
    /// <summary>The plugin: binds the settings and takes the chosen tiles out just before an interior is built
    /// (<see cref="Tiles"/>; the host's list is used by everyone, <see cref="Sync"/>).</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("ainavt.lc.lethalconfig", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.nodeadlyjumps", Name = "No Deadly Jumps", Version = "0.1.0";
        internal const string Description = "Takes deadly jumping puzzles and unguarded deadly drops out of interiors; another tile is built in their place.";
        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<string> AlsoRemove;

        internal static bool On => Enabled == null || Enabled.Value;

        void Awake()
        {
            Log = Logger;
            Enabled = Config.Bind("General", "Enabled", true,
                "Turn the whole mod on or off. When on, every tile switched on in [Tiles], and every tile named in AlsoRemove, is taken out of the interiors, " +
                "and another tile of the same interior is built in its place. Only the host's settings count, and everyone playing needs this mod " +
                "(everyone builds the interior on their own machine). Takes effect from the next moon.");
            AlsoRemove = Config.Bind("General", "AlsoRemove", "",
                "More tiles to take out, by name, separated by commas, for example: LargeForkTileB, StairHoleTile. Case, spaces and underscores don't matter. " +
                "The log lists every tile of an interior the first time it's built, in a line starting \"Tiles in\". Only the host's setting counts.");
            Tiles.Bind(Config);
            Config.SettingChanged += (_, __) => Sync.SendAll();
            LethalConfigSupport.TryRegister(Config, Description, Logger,
                new[] { "General/Enabled", "General/AlsoRemove" }.Concat(Tiles.LiveKeys()).ToArray());
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
#if DEBUG
            SelfTest.Start();
#endif
            var list = Tiles.OwnList();
            Log.LogInfo($"{Name} {Version} loaded; " + (!On ? "it's turned off in the settings" : list.Count == 0 ? "no tiles are set to be taken out" : "taking out: " + string.Join(", ", list)));
        }

        internal static string LastFlow;
        internal static System.Collections.Generic.List<string> LastGone = new System.Collections.Generic.List<string>();
    }

    /// <summary>The one game patch.</summary>
    [HarmonyPatch]
    internal static class GeneratePatch
    {
        /// <summary>Just before DunGen builds an interior: the chosen tiles out, the rest as they were.</summary>
        [HarmonyPatch(typeof(DungeonGenerator), nameof(DungeonGenerator.Generate)), HarmonyPrefix]
        static void BeforeGenerate(DungeonGenerator __instance)
        {
            if (__instance == null || __instance.IsGenerating || __instance.DungeonFlow == null) return;
            var gone = Tiles.Apply(__instance.DungeonFlow, Sync.Current());
            Plugin.LastFlow = __instance.DungeonFlow.name; Plugin.LastGone = gone;
            Plugin.Log.LogInfo($"Building {__instance.DungeonFlow.name}: " + (gone.Count == 0 ? "no tiles taken out" : "took out " + string.Join(", ", gone)));
        }

    }
}
