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
* [Planned fixes, changes & additions (To-do list)](#planned-changes-and-fixes)
* [For developers](#for-developers)

## Current state and features
- Basic functionality:
  - Replaces most enemies with others of the same "rank" (small, normal and boss / elite)
  - Enemies excluded from randomization:
    - Providence is not randomized yet due to complex issues. It can replace other bosses though (WIP)
    - Both Maelstrom encounters are neither randomized nor can they replace other bosses. This is due to unsolved balance issues (WIP)
    - Elder Naytiba phase 1 is excluded from replacing other bosses because it's not a real battle
    - Stationary turrets and Hives are neither randomized nor can they replace other enemies. This is because of balance issues, broken AI, problematic hitboxes and spawn points located above gaps
  - Bosses are shuffled instead of being fully randomized as additonal duplicates would cause complex issues (WIP)
  - Balancing: All enemies have their HP, damage, loot drops, detection range and hardmode stat multipliers set to those of whatever enemy they replace. So most enemy encounters retain the same general difficulty as in vanilla
  - Randomization can be seeded to get predictable results (as long as the other settings are the same as well)
- Bonus options you can enable or modify (not on by default):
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
8. Do not take Adam's hand. Providence is currently not replaced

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
- SoundEventTable
- ZoneEventTable
- ZoneTriggerTable

## Known issues
- Major issues:
  - Exosuit has its AI disabled when replacing Elder phase 2 (probably also when replacing phase 1)
  - The ending cutscene does not trigger, preventing the player from properly finishing the game
  - The boss replacing Providence has no combat animations. Fixing this would likely require removing the cutscene that plays before the fight but I expect that to cause other problems. **For the time being this boss is currently not being replaced so I suggest not taking Adam's hand**
- Minor / rare issues:
  - Some boss battle music triggers are broken: Quiel, Shael and Belial (2nd fight)
  - The enemy on the platform in front of the second power generator for the Hypertube clips into the ground when replaced by a tentacle, preventing you from hitting it with the sword => Todo: Figure out through testing what the spawn event is called and add it to SpecialSpawns list
  - Unidentified Naytiba sometimes freezes in place after certain attacks. You can hit / shoot her to get her to continue fighting => Todo: Figure out the cause
  - The Juggernaut replacement always has its meshScale set to 1.3, probably through the intro cutscene - For some bosses the camera can be troublesome when they're this much larger than normal => Todo: Try removing the cutscene
  - Mann, Scarlet and Elder phase 2 have broken AI if they are placed in the game more than once because there are a lot of different triggers, conditions and effects tied to their spawn event that are required in order for the phase changes to work. All of these would have to be cloned and modified for every copy of the boss
  - If the boss replacing Abaddon 2 is also present elsewhere in the Great Desert (or across the entire game? Untested...) then its AI remains disabled after the intro cutscene => Todo: Try removing the cutscene and modify bSpawnToActive + bHidden. Test whether this breaks the sidequest!
  - Replacing Maelstrom with a different boss can result in unwinnable situations due to ammo shortage + no way to parry or blink. Placing Maelstrom in an arena where you can walk behind it can also make the fight feel rather unbalanced and clunky. For the time being these bosses are excluded from randomization and replacing others => Todo: Try to add ammo drops to the replacement bosses? (RavenBeast has something like that for reference)
  - Certain attacks of ElderPhase2 crash the game if there are multiple copies of him in the loaded area I think... => Todo: Figure out the exact cause
  - Bosses always put a large HP bar at the top of the screen but you can only ever see one of them at a time, preventing you from seeing the one that matters if there are multiple bosses => Todo: Somehow disable this when replacing regular enemies with bosses?
- "Non-issues" which I don't plan on fixing:
  - Some boss cutscenes and death animations are missing. This is usually on purpose to avoid gamebreaking issues
  - Most unremoved boss cutscenes are extremely janky looking. I consider this a positive
  - When Mann changes to phase 2 he can sometimes be seen holding two weapons at once for a short duration
  - The boss replacing Raven has her sword "equipped" for the entire battle
  - Small enemies sometimes spin in place at exponentially increasing speeds while idle and then suddenly stop

## Planned changes and fixes
- High priority:
  - Fix major issues:
    - Figure out a way to make the ending cutscene trigger. First determine which cutscene it is, then try triggering it at a different point in time "manually", for example by replacing the "Adam's death" cutscene (if that is even a thing)
    - Fix shuffled final bosses having their AI disabled => Enable AI through eventOnBattle?
    - Find a way to supplement missing boss music triggers (see Notes.md)
    - Try fixing Exosuit replacement animations by removing the intro cutscene. Also make sure the Elder bosses work when replacing it
  - Publish an early release build
- Low priority:
  - Fix minor issues: See list above...
  - Try adding energy shield effect to Cocoon replacements to make them more obvious
  - More sophisticated enemy scaling to preserve an appropriate level of difficulty that matches the enemy type. Document the level of tankiness and damage output (=> "difficulty rank") of each enemy plus the average stats of each difficulty rank per zone and then use those values as references for the replacements
  - Apply proper scaling to summoned enemies based on the zone of the spawnevent of the summoner
  - (GUI) Allow disabling the "shuffle bosses" setting (requires many other fixes, see above)
  - (GUI) A checklist of every enemy type so the user can prevent specific ones from appearing
  - (GUI) A list of all bosses that lets the user determine how many of them are in the "shuffle pool". If the user reduces the number below the minimum then tell them that empty locations will be filled with random duplicates
- Rough ideas:
  - Make Karakuri minion randomization optional
  - Options for cross-randomizing of enemies between different ranks (also changing their mesh scale maybe)
  - Boss music setting with these options:
    - A: Music is based on the location (vanilla behavior)
    - B: Music is based on the boss
    - C: Random music

## For developers
Requirements: .NET 8 SDK

Testing with UI: `dotnet run` (uses settings from config.json in project folder)

Faster testing without UI: `dotnet run -- -cli` (uses default GlobalSettings)

Publishing: `dotnet publish -c Release -p:OutputType=WinExe`
