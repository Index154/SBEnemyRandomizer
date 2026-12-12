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
- Basic functionality:
  - Replaces most enemies with others of the same "rank" (small, normal and boss / elite)
  - Enemies excluded from randomization:
    - Both Maelstrom encounters are neither randomized nor can they replace other bosses. This is due to unsolved balance issues (WIP)
    - Elder Naytiba phase 1 is excluded from replacing other bosses because it's not a proper battle
    - Stationary turrets and Hives are neither randomized nor can they replace other enemies. This is because of balance issues, broken AI, problematic hitboxes and spawn points located above gaps
  - Bosses are shuffled instead of being fully randomized as additonal duplicates would cause complex issues (WIP)
  - Balancing: All enemies have their HP, damage, loot drops, detection range and hardmode stat multipliers set to those of whatever enemy they replace. So most enemy encounters retain the same general difficulty as in vanilla
  - Randomization can be seeded to get predictable results (as long as the other settings are the same as well)
- Bonus options you can enable or modify (not on by default):
  - You can choose whether boss music is based on the location, based on the replacement boss or randomly shuffled
  - NPCs can be changed to look like random enemies. This is quite janky & funny but can occasionally prevent you from interacting with them. NPC apppearance randomization is not seeded so if you get stuck because of it you can just rerun the randomizer with the same seed to fix the problem
  - A fishing power multiplier
  - Global enemy HP and damage multipliers
  - An additional HP multiplier for Hives

## Usage instructions
**The mod is currently in an early testing stage so no release has been published yet**
1. Download the current release from the [releases page](https://github.com/Index154/SBEnemyRandomizer/releases)
2. Extract the downloaded zip to a folder of your choice
3. Run SBEnemyRandomizer.exe
4. Tweak the randomization options if you like. Options that aren't self-explanatory will provide detailed tooltip explanations if you hover over them with your mouse
5. Click the "Randomize" button
  1. The first time you do this you will be asked to provide the path to SB.exe in your game's installation directory. Usually this path will look similar to this: `C:\Program Files (x86)\Steam\steamapps\common\StellarBlade\SB.exe`
  2. Wait for randomization to finish. Once finished, a mod "SBEnemyRandomizer_P" will be created and placed in your game directory under `.\SB\Content\Paks\~mods`
6. I **strongly** recommend making backups of your save files before using this mod. **Loading vanilla save files with the randomizer installed WILL permanently softlock them!** You can find your save files by opening this path in your file explorer: `%LOCALAPPDATA%\SB\Saved\SaveGames`
7. Launch the game. For each randomization, create a new save file or NG+ cycle! Avoid re-randomizing the enemies mid-playthrough unless you're stuck!

To remove the mod, simply delete the three files with "SBEnemyRandomizer_P" in their name from `StellarBlade\SB\Content\Paks\~mods`. Do note that due to the way enemy spawns work this is likely to softlock all save files you've played on with the enemies randomized.

## How to avoid and fix softlocks
Some normal enemies and most bosses in the game are spawned only *once*. The game remembers whether these enemies have already been spawned and whether they are still alive by recording their state in your save file. Consider a scenario like this:
- You enter a zone and the boss in that zone spawns (long before you enter its arena). The game writes this to your save file
- You close the game and randomize the enemies, changing which boss is placed in that location
- You load the save file again. The game is now unable to restore the state of the boss from your save data because the spawn event no longer matches it. It will not attempt to respawn the boss because bosses are a one-time spawn event (unlike most enemies that can be restored by resting at a camp)
- As a result the boss will **vanish completely**, causing your save file to become softlocked

What this means in practice:
- **Do not** randomize the enemies mid-playthrough unless you're about to move to a new region (AFTER having beating the final boss of the zone)
- If you notice that enemies are missing then rest at a camp to see if it fixes it. This should work for a majority of regular enemies
- If you get softlocked due to missing enemies then there is a way to fix it:
    1. Close the game, run the randomizer, enable the setting "Reset all spawns on zone reset" and randomize the enemies again (you can use the same seed as before). This will make it so all enemies, including bosses, respawn every time you rest at a camp
    2. Launch the game and load the affected save file, then rest at a camp. This should now respawn all enemies in the current zone. Keep playing in this state until you're about to enter a new zone
    3. Before moving on to a new zone, close the game and run the randomizer again using the same seed but without the "Reset all spawns on zone reset" option. This is to prevent enemies in future zones from respawning unnecessarily. You can skip this step if you want but it might have unforseen consequences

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
- Minor or rare issues:
  - Unidentified Naytiba occasionally freezes in place. You can hit / shoot her to get her to continue fighting
  - The boss replacing Juggernaut always has its scale set to 1.3, probably through the intro cutscene somehow - For some bosses the camera and attack hitboxes can be troublesome when they're this much larger than normal => Todo: Test without the cutscene
  - Boss music has not been tested extensively and some replacement themes may not play as expected
  - Juggernaut has its scale set to 1 when replacing some other bosses with intro cutscenes (I think)
  - Replacing Maelstrom with a different boss can result in unwinnable situations due to ammo shortage + no way to parry or blink. Placing Maelstrom in an arena where you can walk behind it can also make the fight feel rather unbalanced and clunky. The weak spots also do not function correctly. For the time being these bosses are excluded from randomization and replacing others => Todo: Try adding ammo drops to the replacement bosses (RavenBeast has something like that for reference)
  - Issues when duplicating of bosses:
    - Mann, Scarlet and Elder phase 2 have broken AI if they are placed in the game more than once because there are a lot of different triggers, conditions and effects tied to their spawn event that are required in order for the phase changes to work. All of these would have to be cloned and modified for every copy of the boss
    - If the boss replacing Abaddon 2 is also present elsewhere in the Great Desert (or across the entire game? Untested...) then its AI remains disabled after the intro cutscene => Todo: Try removing the cutscene and modify bSpawnToActive + bHidden. Test whether this breaks the sidequest!
    - Certain attacks of ElderPhase2 crash the game if there are multiple copies of him in the loaded area I think... => Todo: Figure out the exact cause
    - Every boss the player is in combat with puts a large HP bar at the top of the screen but you can only ever see one of them at a time, preventing you from seeing the one that matters if there are multiple bosses => Todo: Somehow disable this when replacing regular enemies with bosses?
- "Non-issues" which I don't plan on fixing:
  - The choice to fuse with Adam is not available when using this mod. Fighting two random bosses in a row is more fun anyway
  - Some boss cutscenes and death animations are missing. This is usually on purpose to avoid gamebreaking issues
  - Most unremoved boss cutscenes are extremely janky looking. I consider this a positive
  - When Mann changes to phase 2 he can sometimes be seen holding two weapons at once for a short duration
  - The boss replacing Raven has her sword "equipped" for the entire battle
  - Small enemies sometimes spin in place at exponentially increasing speeds while idle and then suddenly stop

## Planned changes and fixes
- Medium priority:
  - Apply proper scaling to summoned enemies based on the zone
  - Inactive Skulling hosts in Matrix 11 shouldn't *always* be replaced by normal-rank enemies
  - Publish first release
- Low priority:
  - More sophisticated enemy scaling to preserve an appropriate level of difficulty that matches the enemy type. Document the level of tankiness and damage output (=> "difficulty rank") of each enemy plus the average stats of each difficulty rank per zone and then use those values as references for the replacements
  - Allow replacing normal enemies with small ones and vice versa
  - Fix remaining minor issues
  - Features reliant on duplication of bosses being unproblematic:
    - The option to replace normal enemies with bosses
    - Allow disabling the "shuffle bosses" setting (see "Issues preventing duplication of bosses")
    - A list of all bosses for the user to determine how many of them are in the "shuffle pool". If the user reduces the number below the minimum then tell them that empty locations will be filled with random duplicates
  - (GUI) A customizable checkbox-list of every enemy so the user can prevent specific ones from appearing at all. Maybe make this part of the config exportable separately from the other settings? Or at least log it when randomizing so the seed can be recreated more easily
- Rough ideas:
  - Make Karakuri minion randomization configurable:
    - A: Dolls are not replaced
    - B: All dolls are replaced by the same enemy
    - C: Dolls are replaced by 9 different enemies (current default)

## For developers
- I will not be accepting AI-generated contributions
- Build requirements: .NET 8 SDK
- Testing with UI: `dotnet run` (uses settings from config.json in project folder)
- Faster testing without UI: `dotnet run -- -cli` (uses defaults in GlobalSettings.cs, optionally override seed with `-seed=123`)
- Publishing: `dotnet publish -c Release -p:OutputType=WinExe`
- Latest check of retoc version: 08.12.2026 (0.1.5)
- Latest check of UAssetAPI version: 08.12.2026 (1.1.0)