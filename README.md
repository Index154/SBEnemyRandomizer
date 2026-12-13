# Stellar Blade Enemy Randomizer
An enemy randomizer mod for Stellar Blade running on Windows x64.

If you use, adapt, or redistribute this project, please credit me (Index154) and link back to this repository!

Thank you to the developers of third-party software **[Retoc](https://github.com/trumank/retoc)**, **[UAssetAPI](https://github.com/atenfyr/UAssetAPI)** and **[Avalonia](https://github.com/AvaloniaUI/Avalonia)** which are included in this project! (See `LICENSE.md` for respective licenses)

## Table of Contents
* [Current state and features](#current-state-and-features)
* [Usage instructions](#usage-instructions)
* [How to avoid and fix softlocks](#how-to-avoid-and-fix-softlocks)
* [Compatibility](#compatibility)
* [Known issues](#known-issues)
* [Planned changes and fixes](#planned-changes-and-fixes)
* [For developers](#for-developers)

## Current state and features
- Basic features:
  - Replaces most enemies with other random enemies of the same rank
  - Bosses are shuffled as to not create duplicates. Duplicate bosses would cause complex issues (WIP)
  - Level scaling: Enemy stats are corrected, taking into account both the zone and how strong an enemy would usually be compared to others of the same rank. Loot drops and detection range of the original spawn are retained
  - Randomization can be seeded to get repeatable results
  - Some enemies are excluded from randomization:
    - Both Maelstrom encounters are neither randomized nor can they replace other bosses. This is due to unsolved balance issues (WIP)
    - Elder Naytiba phase 1 is excluded from replacing other bosses because it's not a proper / interesting battle
    - Stationary turrets and hives are neither randomized nor can they replace other enemies. This is because of balance issues, broken AI, problematic hitboxes and spawn points located above pits
- Bonus options:
  - You can choose whether boss music is based on the location, based on the replacement boss or randomly shuffled
  - NPCs can be changed to look like random enemies. This is funny but can occasionally make interacting with them impossible. NPC apppearance randomization is not seeded so if you get stuck because of it you can just rerun the randomizer with the same seed to fix the problem
  - A fishing power multiplier
  - Enemy HP and damage multipliers
  - An additional HP multiplier for hive & cocoon enemies

## Usage instructions
1. Download the current release from the [releases page](https://github.com/Index154/SBEnemyRandomizer/releases)
2. Extract the downloaded zip to an empty folder of your choice
3. Run SBEnemyRandomizer.exe
4. Tweak the randomization options if you like. Some options will provide tooltip explanations if you hover over them with your mouse
5. Click the "Randomize" button
  1. The first time you do this you will be asked to provide the path to SB.exe in your game's installation directory. The path should be similar to this: `C:\Program Files (x86)\Steam\steamapps\common\StellarBlade\SB.exe`
  2. Wait for randomization to finish. Once finished, a mod "SBEnemyRandomizer_P" will be created and placed in your game directory under `\SB\Content\Paks\~mods`
6. I **strongly** recommend making backups of your save files before using this mod. **Loading vanilla save files with the randomizer installed WILL permanently softlock them!** You can find your save files by opening this path in your file explorer: `%LOCALAPPDATA%\SB\Saved\SaveGames`
7. Launch the game. Create a new save file or NG+ cycle for each randomization. Avoid re-randomizing the enemies mid-playthrough unless you're stuck.

Note: The option to fuse with Adam is not available when using the mod.

To remove the mod, simply delete the three files with "SBEnemyRandomizer_P" in their name from `StellarBlade\SB\Content\Paks\~mods`. Do note that due to the way enemy spawns work this will likely softlock all save files you've played on with the enemies randomized.

## How to avoid and fix softlocks
Some normal enemies and most bosses in the game are spawned only *once*. The game remembers whether these enemies have already been spawned and whether they are still alive by recording their state in your save file. Consider a scenario like this:
- You enter a zone and the boss in that zone spawns (long before you enter its vicinity!). The game writes the state of this boss to your save file during the next autosave
- You close the game and randomize the enemies, changing which boss is placed in that spawn location
- You load the save file again. The game is now unable to restore the state of the boss from your save data because the spawn event no longer matches it. It will *not* attempt to respawn the boss because bosses are a one-time spawn event (unlike most enemies which can be fixed by resting at a camp)
- As a result the boss will **vanish completely**, causing your save file to become softlocked

What this means in practice:
- **Do not** randomize the enemies mid-playthrough unless you're about to move to a new region (AFTER having beating the final boss of the zone)
- If you notice missing spawns then rest at a camp to see if it fixes it. This should work for a majority of regular enemies
- The randomizer provides an option to help fix softlocks if you encounter one:
    1. Close the game, run the randomizer, enable the setting "Respawn enemies on reset" and randomize the enemies again (you can use the same seed as before. Check the log file). This will make it so all enemies, including bosses, respawn every time you rest at a camp
    2. Launch the game and load the affected save file, then rest at a camp. This should now respawn all enemies in the current zone. Keep playing in this state until you're about to enter a new zone
    3. Before moving on to a new zone, close the game and run the randomizer again using the same seed but without the "Respawn enemies on reset" option. This is to prevent enemies in future zones from respawning unnecessarily. You can skip this step if you want but it might have unforseen consequences

## Compatibility
The randomizer is incompatible with mods that make changes to any of the following game files:
- AchievementTable
- CharacterTable
- CharacterMoveTable
- ConditionTable
- EffectTable
- EventActorEffectTable
- EventNewGamePlusSpawnTable
- EventSpawnTable
- EventTheaterTable
- LevelTargetFilter
- M_Tachy_AI
- SkillActiveStepTable
- SoundEventLevelSequenceTable
- SoundEventTable
- ZoneEventTable
- ZoneTriggerTable

## Known issues
- Minor issues:
  - Inactive Skulling hosts in Matrix 11 are always be replaced by normal-rank enemies. This is not ideal because in vanilla you would be able to prevent them from "reviving"
  - Unidentified Naytiba occasionally freezes in place. You can hit / shoot her to get her to continue fighting
  - Boss music has not been tested extensively. Some replacement themes may not play as expected. Reports of specific cases of this are much appreciated
  - Juggernaut has its size set to 100% when replacing some bosses. It should instead be set to 130%
- Issues with inoptimal workarounds:
  - Replacing Maelstrom with a different boss can result in unwinnable situations due to ammo shortage + no way to parry or blink. Placing Maelstrom in an arena where you can walk behind it can also make the fight feel rather unbalanced and clunky. The weak spots also do not function correctly. For the time being these bosses are excluded from randomization and replacing others => Todo: Try adding ammo drops to the replacement bosses (RavenBeast has something like that for reference)
  - Issues when duplicating bosses:
    - Mann, Scarlet and Elder phase 2 have broken AI if they are placed in the game more than once because there are a lot of different triggers, conditions and effects tied to their spawn events that are required in order for the phase changes to work. All of these would have to be cloned and modified for every copy of the boss
    - If the boss replacing Abaddon 2 is also present elsewhere in the Great Desert (or across the entire game? Untested...) then its AI remains disabled after the intro cutscene => Todo: Try removing the cutscene and modify bSpawnToActive + bHidden. Test whether this breaks the sidequest!
    - Certain attacks of ElderPhase2 crash the game if there are multiple copies of him in the loaded area I think... => Todo: Figure out the exact cause
    - An HP bar is displayed at the top of the screen for every boss you are in combat with but you can only ever see one of them at a time, preventing you from seeing the one that matters if there are multiple bosses => Todo: Somehow disable this when replacing regular enemies with bosses
- Inconsequential issues I don't plan on fixing:
  - The choice to fuse with Adam is not available when using this mod. Fighting two random bosses in a row is more fun anyway
  - Some boss cutscenes and death animations are missing. This is usually on purpose to avoid gamebreaking issues
  - Most remaining boss cutscenes are very janky. I consider this a positive
  - The boss replacing Raven has her sword attached to some part of its model
  - When Mann changes to phase 2 he can sometimes be seen holding two weapons at once for a moment
  - Small enemies sometimes spin in place at exponentially increasing speeds for a short duration while idle

## Planned changes and fixes
- Medium priority:
  - Publish the first release!
    - Have a few people test it first to make sure it's not somehow super broken on other PCs
    - Make a post in the game's discord
    - Ping people in the AP thread
    - Make a showcase video
    - Post on reddit, steam forums, etc.?
    - Inform content creators, maybe?
- Low priority:
  - Add a setting to enable replacing normal enemies with small ones and vice versa
  - Fix inactive Skulling hosts always being replaced. Options:
    - Never replace them but make small enemies in the zone able to possess them and summon random enemies (figure out how this works)
    - Make replacements have a certain chance to occur
    - Never replace them but also don't replace Skullings in the zone so they can possess them and summon random enemies
  - Fix remaining minor issues
  - Features reliant on duplication of bosses:
    - (See "Issues when duplicating bosses")
    - The option to replace normal enemies with bosses
    - The option to disable the "shuffle bosses" setting
    - A list of all bosses for the user to determine how many of them are in the "shuffle pool". If the user reduces the number below the minimum then tell them that empty locations will be filled with random duplicates
  - (GUI) A customizable checkbox-list of every enemy so the user can prevent specific ones from appearing at all. Maybe make this part of the config exportable separately from the other settings? Or at least log it when randomizing so the seed can be recreated more easily
- Rough ideas:
  - Make all cutscenes skippable for QoL and replayability?
  - Configurable Karakuri minion randomization:
    - A: Do not randomize
    - B: All dolls are replaced by the same enemy
    - C: Dolls are replaced by 9 different enemies (current default)

## For developers
- AI-generated contributions will not be accepted
- Build requirements: .NET 8 SDK
- Testing with GUI: `dotnet run` (uses settings from config.json in project folder)
- Testing without GUI: `dotnet run -- -cli` (uses defaults in GlobalSettings.cs, optionally override seed with `-seed=123`)
- Publishing: `dotnet publish -c Release -p:OutputType=WinExe`
- Publishing with console logging: `dotnet publish -c Release`
- Latest check of retoc version: 08.12.2026 (v0.1.5)
- Latest check of UAssetAPI version: 08.12.2026 (v1.1.0)