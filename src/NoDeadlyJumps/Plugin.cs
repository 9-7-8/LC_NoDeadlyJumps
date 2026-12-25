using System.Collections.Generic;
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
    [BepInDependency(LethalConfigSupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Unlock.CrdGuid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Unlock.SectionsGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.nodeadlyjumps", Name = "No Deadly Jumps", Version = "0.2.1";
        internal const string Description = "Takes deadly jumping puzzles and unguarded deadly drops out of interiors; another tile is built in their place. On from the start, or bought in the store or researched with Company R&D (a setting).";
        internal static ManualLogSource Log;
        internal static ConfigEntry<string> AlsoRemove;

        /// <summary>The layout built last and what was taken out of it (read by the game test).</summary>
        internal static string LastFlow;
        internal static List<string> LastGone = new List<string>();

        /// <summary>Take tiles out now? Only once unlocked (Unlock.cs; AutoOn by default). The host's answer; clients use the host's list (Sync).</summary>
        internal static bool On => Unlock.ModeEntry == null || Unlock.Active;

        void Awake()
        {
            Log = Logger;
            Unlock.Bind(Config);
            AlsoRemove = Config.Bind("General", "AlsoRemove", "",
                "More tiles to take out, by name, separated by commas, for example: LargeForkTileB, StairHoleTile. Case, spaces and underscores don't matter. " +
                "The log lists every tile of an interior the first time it's built, in a line starting \"Tiles in\". Only the host's setting counts.");
            Tiles.Bind(Config);
            Config.SettingChanged += (_, __) => Sync.SendAll();
            Unlock.Changed += Sync.SendAll;
            LethalConfigSupport.TryRegister(Config, Description, Logger,
                new[] { "General/UnlockedBy", "General/Price", "General/AlsoRemove" }.Concat(Tiles.LiveKeys()).ToArray());
            Unlock.Register();
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
#if DEBUG
            SelfTest.Start();
#endif
            var list = Tiles.OwnList();
            Log.LogInfo($"{Name} {Version} loaded; unlocked by {Unlock.Mode}{(Unlock.Mode == UnlockedBy.Store ? " ($" + Unlock.Price + ")" : "")}; " + (!On ? "off until it's unlocked" : list.Count == 0 ? "no tiles are set to be taken out" : "taking out: " + string.Join(", ", list)));
        }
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
