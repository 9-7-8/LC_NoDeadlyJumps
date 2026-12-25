# No Deadly Jumps

![Lethal Company: made for v81](https://img.shields.io/badge/Lethal%20Company-made%20for%20v81-3f9b57?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-3f9b57?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
![status: pre-release](https://img.shields.io/badge/status-pre--release-3f9b57?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-3f9b57?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_NoDeadlyJumps/blob/HEAD/LICENSE)

**Lost a full bag of scrap to a jumping puzzle over a bottomless pit? Slipped off a catwalk with no railing and fell
forever?** No Deadly Jumps takes those rooms out of the interiors before they're built, and builds another room of the
same interior in their place. Monsters still kill you. Bad jumps don't.

**[Settings editor](https://9-7-8.github.io/LC_NoDeadlyJumps/)**: pictures of the rooms, and it makes the settings file
for you.

## What you get

- **No more parkour deaths.** The lava jumping puzzle in the Tomb, the bottomless drops in Liminal Pools, the split
  catwalk in the Facility and the stairwell pit and split catwalk in the Bozoros circus are gone by default: rooms that
  are a jumping puzzle, or have nothing between you and a deadly fall. Nine rooms in all.
- **You choose the rest.** 30 rooms with deadly drops each have their own switch, and you can name any other room from
  any interior mod.
- **Another room takes its place.** Interiors are built as before from their own rooms. The layout never picks the
  rooms you took out.
- **Same interior for everyone.** The host's choice is sent to every player.
- **Optional: earn it.** It can be on from the start (the default), bought once at the terminal (`buy no deadly jumps`,
  $150), or researched with Company R&D.

Problems this fixes: dying to a fall in the facility, bottomless pits, deadly catwalks, parkour and jumping puzzles in
modded interiors, losing all your scrap to a missed jump, lava parkour in the Tomb.

## What it needs

- Lethal Company v81 and [BepInEx 5](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/).
- **Everyone in the lobby needs it**, because every player builds the interior on their own computer. Only the host's
  settings count. If the host doesn't have it, nothing is taken out.
- Works with [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) (settings in game),
  [Company R&D](https://github.com/9-7-8/company-rnd) (research) and
  [Store Sections](https://github.com/9-7-8/LC_StoreSections) (the store line goes under EASY MODE).

## Settings

Open the [settings editor](https://9-7-8.github.io/LC_NoDeadlyJumps/), tick the rooms to take out, press Download
settings, and put the file in your profile's `BepInEx/config` folder. Or change `nine78.nodeadlyjumps.cfg` by hand or
in LethalConfig. Changes count from the next moon.

- `UnlockedBy`: `AutoOn` (default, on from the start), `Store` (bought once, kept until the crew is fired) or
  `CompanyRnD` (researched; sold in the store if Company R&D isn't installed). There is no off switch: uninstall it.
- `Price` (150): the store price.
- `AlsoRemove`: any other rooms, by name, separated by commas. The game's log lists every room of an interior the first
  time it's built, in a line starting "Tiles in".
- `[Tiles]`: one switch per listed room.

## Install

Download the zip from the [releases page](https://github.com/9-7-8/LC_NoDeadlyJumps/releases) and import it in your mod
manager (r2modman or Gale: import local mod), or copy the zip's `BepInEx` folder into the game folder.

## Known limits

- The settings editor shows 25 of the 30 rooms. The five Bozoros circus rooms have switches in the settings file only.
- Rooms another mod places by its own rules, from lists that aren't part of the interior's layout, aren't covered.
- If every room in one of an interior's lists is on your list, that list is left as it is.

## Testing

Tested on v81 with the common core mods: a game test that checks the listed rooms are never built, and two game copies
playing together with the same interior on both. Only the game's own interiors were built in those tests; the modded
interiors' rooms are matched by name and have not been built in a test. The store and research options have not been
run in the game. Not yet played by people.

## Licence

[GPL-3.0](https://github.com/9-7-8/LC_NoDeadlyJumps/blob/HEAD/LICENSE).

Found a bug or a room that should be on the list? Open an issue on
[GitHub](https://github.com/9-7-8/LC_NoDeadlyJumps/issues). Developers: see
[DEVELOPERS.md](https://github.com/9-7-8/LC_NoDeadlyJumps/blob/HEAD/DEVELOPERS.md).
