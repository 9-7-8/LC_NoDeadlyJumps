using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DunGen;
using DunGen.Graph;
using UnityEngine;

namespace NoDeadlyJumpsMod
{
    /// <summary>Game test (Debug builds only; the Release build leaves this folder out). Runs only with --ndj-test, next to
    /// Modpack Builder's smoke test (which hosts and lands). It adds the five other Facility tiles from the survey to
    /// AlsoRemove, so the Facility (the game's own interior) loses six tiles, then once landed checks: the interior was built
    /// with the list applied, none of the listed tiles is in it, and for every interior loaded, the listed tiles are out of
    /// its lists while the rest are back as they were. Lines start "NDJ FACT" / "NDJ PASS|FAIL".</summary>
    internal static class SelfTest
    {
        internal static readonly string[] Extra = { "CatwalkTile2x1", "LargeForkTileB", "StairHoleTile", "SmallStairTile", "4x4 Big_Stair Tile" };

        internal static void Start()
        {
            if (!Environment.GetCommandLineArgs().Contains("--ndj-test")) return;
            Plugin.AlsoRemove.Value = string.Join(", ", Extra);
            var go = new GameObject("NoDeadlyJumpsSelfTest") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<Runner>();
            Plugin.Log.LogInfo("NDJ game test armed");
        }

        static int facts, fails;
        static void Fact(string key, object value) { facts++; Plugin.Log.LogInfo($"NDJ FACT {key} = {value}"); }
        static void Check(string key, bool ok, string detail)
        {
            if (!ok) fails++;
            Plugin.Log.LogInfo($"NDJ {(ok ? "PASS" : "FAIL")} {key}: {detail}");
        }

        class Runner : MonoBehaviour
        {
            void Start() => StartCoroutine(Run());

            IEnumerator Run()
            {
                while (true)
                {
                    var sor = StartOfRound.Instance;
                    if (sor != null && GameNetworkManager.Instance?.localPlayerController != null && sor.shipHasLanded && !sor.inShipPhase) break;
                    yield return new WaitForSeconds(1f);
                }
                yield return new WaitForSeconds(3f);
                try { Body(); } catch (Exception e) { Check("run", false, e.ToString()); }
                Plugin.Log.LogInfo($"NDJ RESULT {(fails == 0 ? "PASSED" : "FAILED")}: {fails} failed checks, {facts} facts");
            }

            void Body()
            {
                var list = Sync.Current();
                var want = new HashSet<string>(list.Select(Tiles.Norm));
                Fact("list", string.Join(", ", list));
                Check("host_uses_own_list", list.SequenceEqual(Tiles.OwnList()), "the host (or single player) uses its own settings");
                Check("defaults_and_extra", Tiles.Known.Where(t => t.on).All(t => want.Contains(Tiles.Norm(t.name))) && Extra.All(e => want.Contains(Tiles.Norm(e))),
                    "her 7 picks are on by default and AlsoRemove's names are added (spaces and underscores ignored)");

                var flow = RoundManager.Instance?.dungeonGenerator?.Generator?.DungeonFlow;
                Fact("interior", flow?.name);
                Check("applied_to_this_build", flow != null && Plugin.LastFlow == flow.name, $"the patch ran before this interior was built (last: {Plugin.LastFlow}, took out: {string.Join(", ", Plugin.LastGone)})");
                var built = FindObjectsOfType<Tile>().Select(t => t.gameObject.name.Replace("(Clone)", "").Trim()).ToList();
                Fact("tiles_built", $"{built.Count}: " + string.Join(", ", built.Distinct().OrderBy(n => n)));
                var bad = built.Where(n => want.Contains(Tiles.Norm(n))).Distinct().ToList();
                Check("none_built", built.Count > 0 && bad.Count == 0, bad.Count == 0 ? $"none of the {built.Count} tiles is on the list" : "built anyway: " + string.Join(", ", bad));
                if (flow != null && flow.name.StartsWith("Level1Flow"))
                    Check("facility_took_six", Plugin.LastGone.Count >= 6, "the Facility lost " + string.Join(", ", Plugin.LastGone));

                // every interior loaded: listed tiles out, the rest back; then back to the list again
                var flows = Resources.FindObjectsOfTypeAll<DungeonFlow>().Where(f => f != null).Distinct().ToList();
                int out_ = 0, kept = 0, restored = 0; var problems = new List<string>();
                foreach (var f in flows)
                {
                    var none = Tiles.Apply(f, new string[0]);
                    var all = Tiles.Known.Select(t => t.name).Concat(Extra).Where(n => Tiles.Offered(f, n)).ToList();
                    restored += all.Count;
                    var gone = Tiles.Apply(f, list);
                    foreach (var n in all)
                    {
                        if (!want.Contains(Tiles.Norm(n))) { if (Tiles.Offered(f, n)) kept++; else problems.Add($"{f.name}: {n} was taken out but isn't listed"); }
                        else if (!Tiles.Offered(f, n)) out_++;
                        else if (!gone.Contains(n)) Fact("left_alone", $"{f.name}: {n} (the only tile of a list)");
                        else problems.Add($"{f.name}: {n} still offered");
                    }
                    if (none.Count != 0) problems.Add($"{f.name}: an empty list took out {string.Join(", ", none)}");
                }
                Fact("interiors_checked", $"{flows.Count}: " + string.Join(", ", flows.Select(f => f.name)));
                Check("every_interior", problems.Count == 0 && restored > 0, $"{out_} listed tiles out, {kept} unlisted surveyed tiles kept, {restored} found again once the list was empty" + (problems.Count > 0 ? "; " + string.Join("; ", problems) : ""));
            }
        }
    }
}
