# No Deadly Jumps

A Lethal Company (v81) mod that takes chosen tiles out of interiors before they're built: deadly jumping puzzles and
deadly drops with nothing between you and the fall. Another tile of the same interior is built in each one's place.

**Settings editor with pictures of every tile: https://9-7-8.github.io/LC_NoDeadlyJumps/** (outside the game; it makes
the settings file for you).

- **Status:** 0.2.1 in the source (code clean-up, not released); 0.2.0, GitHub pre-release (2026-12-23; 0.1.1 on 2026-12-12, 0.1.0 on 2026-12-09). Not on Thunderstore. Not yet played by people.
- **Store page text:** [`release/README.md`](release/README.md).
- **Licence:** GPL-3.0.

## Which tiles

A survey plugin loaded every interior in our test pack (11 interiors, 181 tiles), placed each tile on its own and
looked for drops that kill (26 m or more, or a kill zone) and for gaps a player has to jump. 25 tiles came up. Being
able to fall isn't enough to take a tile out by default: it has to be an obvious jumping puzzle, or have nothing between
you and the fall. Seven are taken out by default:

| Tile | Interior |
|---|---|
| BottomlessPlusHallway | Liminal Pools |
| CatwalkTile2x1Split | Facility |
| DoublePoolsRoom | Liminal Pools |
| Egypt_Corridor_LavaParkour | Tomb (Egypt) |
| Inverse | Liminal Pools |
| NewAppTile | Liminal Pools |
| TheBiggestOne | Liminal Pools |

The other 18 have a switch each, off by default: LargeForkTileB, CatwalkTile2x1, StairHoleTile, SmallStairTile and
4x4BigStairTile (Facility); MineshaftStartTile (Mineshaft); SCPHall_HC, SCP_3Way_HC and SCP_HC_Nuclear (SCP
Foundation); spiralRoomContainer and CircleGuyManTile (Liminal Pools); Egypt_Corridor_Parkour and the four
(VA)Egypt_RuinedRoom tiles (Tomb); Apparatus room (Site-112); Catwalky (Liminal House). Pictures of all 25 are on the
settings editor. Any other tile can be named in `AlsoRemove`.

## Settings (`BepInEx/config/nine78.nodeadlyjumps.cfg`)

| Section | Key | Default | What it does |
|---|---|---|---|
| General | UnlockedBy | AutoOn | How the crew gets it (0.2.0): AutoOn (on from the start), Store (bought once in the terminal store, kept until fired), CompanyRnD (a one-level Company R&D project, tag `climbing`; Store without Company R&D, one log warning). No off: uninstall it |
| General | Price | 150 | Store price (0..2000); the line is in Store Sections' EASY MODE section (order 640) |
| General | AlsoRemove | (empty) | More tile names, separated by commas. Case, spaces, underscores and hyphens don't matter |
| Tiles | one per surveyed tile | true for the seven above | true = taken out |

All of them show in LethalConfig when it's installed (soft dependency) and take effect from the next moon.

## How it works

| What | Where |
|---|---|
| Prefix on `DunGen.DungeonGenerator.Generate()` | `GeneratePatch.BeforeGenerate` (Plugin.cs): just before an interior is built, every tile list (`TileSet.TileWeights.Weights`) the layout uses is put back as it first was, then the listed tiles are taken out of it. The lists come from `DungeonFlow.GetUsedTileSets()` (graph nodes, archetypes and branch caps) and the layout's `TileInjectionRules`. DunGen then picks another tile from the same list. A list is never emptied: if every tile in it is listed, it's left as it is and the log says so |
| Postfix on `StartOfRound.Start` | `Sync`: each player builds the interior on their own machine from the same seed, so everyone must take out the same tiles. A client asks the host for its list (named message `nine78.nodeadlyjumps.ask`), and the host answers (`nine78.nodeadlyjumps.list`), and sends it to everyone again when its settings change. A client that gets no answer (the host doesn't have the mod) takes nothing out |
| Log lines | `Tiles in <layout>: ...` the first time each layout is built (the names for AlsoRemove), and `Building <layout>: took out ...` each time |
| `Unlock.cs` (0.2.0) | The host works out whether the mod is on (AutoOn; Store: bought, saved in the save file as `NoDeadlyJumps_Bought`, lost in `StartOfRound.ResetShip`; CompanyRnD: `CompanyRnD.Api.IsResearched("nodeadlyjumps.unlock")`, the project added with `Api.AddUnlock` and hidden with `HideProject` when not in that mode) and sends it with its mode and price (`nine78.nodeadlyjumps.unlock.*` messages); again in a `StartOfRound.StartGame` prefix, so research or a LethalConfig change counts from the next moon. While it's off the host's list is empty (`Plugin.On`), and `Unlock.Changed` sends the list again. The store line is written after `[buyableItemsList]`; `buy no deadly jumps` / `info no deadly jumps` are answered in a `ParsePlayerSentence` prefix. `Api.IsActive` for other mods |

Every game method patched (all Harmony, in `[HarmonyPatch]` classes):

| Method | Kind | Class | Why |
|---|---|---|---|
| `DunGen.DungeonGenerator.Generate` | prefix | `GeneratePatch` | Take the listed tiles out just before an interior is built |
| `StartOfRound.Start` | postfix | `Sync` | The lobby is up: the host answers requests for its tile list, a client asks for it |
| `StartOfRound.Start` | postfix | `Unlock` | The host reads the purchase from the save and answers; a client asks for the host's state |
| `StartOfRound.OnDestroy` | prefix | `Unlock` | Leaving the lobby: message handlers and this lobby's state are dropped |
| `StartOfRound.StartGame` | prefix | `Unlock` | The lever: research or a changed setting counts on this moon |
| `StartOfRound.ResetShip` | postfix | `Unlock` | Fired: the purchase is lost |
| `GameNetworkManager.SaveGame` | postfix | `Unlock` | The purchase is saved with the ship (host) |
| `Terminal.ParsePlayerSentence` | prefix, high priority | `Unlock` | Answers `buy` / `info no deadly jumps` |
| `Terminal.TextPostProcess` | prefix | `Unlock` | Writes the store line after `[buyableItemsList]` |

**Everyone needs the mod**, with any settings: only the host's count. Tiles placed by another mod's own
`TileInjectionMethods` with tile lists that aren't in the layout aren't covered.

## Building

`dotnet build -c Release src/NoDeadlyJumps`. `python -I tools/package_release.py` builds, checks the release DLL has no
test code, and makes `release/No_Deadly_Jumps-<version>.zip`. `python -I tools/make_editor.py` rebuilds the settings
editor (`docs/index.html`) from `docs/template.html`, `docs/tiles.json` and the defaults in `Tiles.cs`. `python -I
tools/make_icon.py` draws the icon.

## Testing

Game test: Debug build only, `--ndj-test` next to Modpack Builder's smoke test (which hosts and lands), with the Core
essentials set and Blame Finder. It adds the other five Facility tiles to `AlsoRemove`, then checks the list, that the
patch ran for the interior just built, that none of the listed tiles was built, and that in every loaded interior the
listed tiles are out of the lists and the rest are back.

**0.1.0 (2026-12-09)** (Core essentials set, Modpack Harmonizer 0.1.25, Blame Finder):

| Run | Moon | Result |
|---|---|---|
| solo 1, Debug `--ndj-test` | Experimentation | 3 checks failed: the patch never ran (its class had no `[HarmonyPatch]`, so Harmony skipped it). Fixed. |
| solo 2, Debug `--ndj-test` | Experimentation | All 6 checks pass: the Facility lost CatwalkTile2x1Split, CatwalkTile2x1, LargeForkTileB, StairHoleTile, SmallStairTile and 4x4BigStairTile; none of the 54 tiles built was on the list; in all 5 loaded layouts 33 listed tiles were out, the unlisted ones kept, and all 34 came back with an empty list. |
| LAN, two game copies, release zip | Experimentation | The client got the host's list; both built Level1Flow without CatwalkTile2x1Split; smoke test (menu, join, land, client death, orbit): 0 host/client differences. Nothing from this mod in Blame Finder's reports. |

Only the game's own interiors were loaded in these runs; the modded interiors' tiles (Liminal Pools, Tomb, SCP, Site-112, Liminal House, Mineshaft start) are matched by the same names, but not yet built in a test.
