# No Deadly Jumps

![Lethal Company: made for v81](https://img.shields.io/badge/Lethal%20Company-made%20for%20v81-3f9b57?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-3f9b57?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
![status: pre-release](https://img.shields.io/badge/status-pre--release-3f9b57?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-3f9b57?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_NoDeadlyJumps/blob/HEAD/LICENSE)

**Lost a full bag of scrap to a jumping puzzle over a bottomless pit? Slipped off a catwalk with no railing and fell
forever?** No Deadly Jumps takes those rooms out of the interiors before they're built, and builds another room of the
same interior in their place. Monsters still kill you. Bad jumps don't.

## Why install it

- **No more parkour deaths.** The lava jumping puzzle in the Tomb, the bottomless drops in Liminal Pools and the split
  catwalk in the Facility are gone by default: rooms that are a jumping puzzle, or have nothing between you and a
  deadly fall.
- **You choose the rest.** 25 rooms with deadly drops each have their own switch, and you can name any other room from
  any interior mod.
- **See before you choose.** The [settings editor](https://9-7-8.github.io/LC_NoDeadlyJumps/) shows two pictures of
  every room and makes the settings file for you.
- **Same interior for everyone.** The host's choice is sent to every player, so nobody walks through a wall that
  isn't there for someone else.
- **Nothing else changes.** Interiors are built just as before, from their own rooms: the layout simply never picks
  the rooms you took out.

## Problems this fixes

Dying to a fall in the facility, bottomless pits, deadly catwalks, parkour and jumping puzzles in modded interiors,
falling to your death with all your scrap, losing loot to a missed jump, fall damage deaths in Liminal Pools, lava
parkour in the Tomb.

## Settings

Open the [settings editor](https://9-7-8.github.io/LC_NoDeadlyJumps/), tick the rooms to take out, press Download
settings, and put the file in your profile's `BepInEx/config` folder. Or change them in game with LethalConfig.

- `UnlockedBy`: how the crew gets it. `AutoOn` (default): on from the start. `Store`: bought once in the terminal store
  (`buy no deadly jumps`, `Price` $150; under EASY MODE with Store Sections), kept until the crew is fired. `CompanyRnD`:
  researched with Company R&D (sold in the store without it). Until then, interiors are built as in the game. To turn the
  mod off, uninstall it.
- `AlsoRemove`: any other rooms, by name, separated by commas. The game's log lists every room of an interior the first
  time it's built, in a line starting "Tiles in".
- `[Tiles]`: one switch per surveyed room.

Changes take effect from the next moon.

## Playing together

**Everyone needs the mod** (every player builds the interior on their own machine). Only the host's settings count.

## Testing

Tested on v81 with the common core mods (LethalConfig, MoreCompany, LethalLevelLoader, Lategame Upgrades and others): a game test that checks the listed rooms are never built, and two game copies playing together (same interior on both).

<details><summary>Every test run</summary>

| Run | Result |
|---|---|
| Solo, game test, Experimentation | Fixed a patch that didn't run |
| Solo, game test, Experimentation | All checks pass: six Facility rooms taken out, none built |
| Two game copies, Experimentation | Same rooms taken out on both, 0 differences |

</details>

Found a bug or a room that should be on the list? Open an issue on
[GitHub](https://github.com/9-7-8/LC_NoDeadlyJumps/issues).
