# Changelog

## 0.2.1
- Code clean-up; no change in behaviour.

## 0.2.0
- **How the crew gets it** (setting `General / UnlockedBy`, replaces `General / Enabled`): `AutoOn` (default) is on from
  the start, as before. `Store` makes it a one-time purchase in the terminal store (`No Deadly Jumps`, $150 by default,
  setting `General / Price`; in an EASY MODE section with Store Sections), kept with the ship until the crew is fired.
  `CompanyRnD` makes it a one-level Company R&D research project (fed by climbing-like scrap); without Company R&D it's
  sold in the store instead. Until then, interiors are built as in the game. The host's setting counts for everyone; a
  change counts from the next moon. To turn the mod off, uninstall it.
- For other mods: `NoDeadlyJumpsMod.Api.IsActive`.

## 0.1.1
- New: Bozoros' circus interior. Its stairwell pit (Circus_StairHoleTile) and split catwalk (Circus_CatwalkTile2x1Split) are taken out by default, like the Facility's split catwalk; its small stairwell, plain catwalk and big stair room have switches, off by default. Every one of its tile lists keeps tiles, so the interior still builds. No pictures for these in the settings page yet.

## 0.1.0
- First version: takes chosen tiles out of interiors before they're built; another tile of the same interior goes in each one's place.
- Seven tiles out by default (deadly jumping puzzles, and deadly drops with nothing to stop you): BottomlessPlusHallway, CatwalkTile2x1Split, DoublePoolsRoom, Egypt_Corridor_LavaParkour, Inverse, NewAppTile, TheBiggestOne.
- A switch for each of 25 surveyed tiles, plus AlsoRemove for any other tile by name. LethalConfig support.
- The host's list is used by every player, so everyone gets the same interior.
- A settings editor outside the game, with pictures of every tile: https://9-7-8.github.io/LC_NoDeadlyJumps/
