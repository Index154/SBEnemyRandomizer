using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text;
using UAssetAPI;
using UAssetAPI.ExportTypes;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;
using static SBEnemyRandomizer.src.GlobalSettings;
using static SBEnemyRandomizer.src.GameData;
using static SBEnemyRandomizer.src.Logger;

namespace SBEnemyRandomizer.src;

static class Func{
    
    async public static Task Randomizer(IProgress<int>? progress = null, CancellationToken token = default)
    {
        gamePakPath = $"{gamePath}/SB/Content/Paks";
        Directory.CreateDirectory(unpackTablePath);
        Directory.CreateDirectory(repackTablePath);
        Directory.CreateDirectory(unpackAIPath);
        Directory.CreateDirectory(repackAIPath);
        if(!File.Exists(Path.Combine(gamePakPath, "pakchunk3-WindowsNoEditor.ucas"))) dlcPresent = false;

        // Extract uassets from the game files and convert to legacy format using retoc
        Log("Unpacking assets...");
        foreach(string ass in assetNames) await RetocToLegacy($"{ass}.uasset");

        // Random seed
        bool noSeed = false;
        if(seed == 0) noSeed = true;
        if(seed == 0) seed = new Random().Next(1, int.MaxValue);
        int categorySeed = new Random(seed).Next(int.MinValue, int.MaxValue);
        Random rndCategory = new(categorySeed);
        Random rndAlias = new(seed);
        lastUsedSeed = seed;
        
        // Load assets
        Log("Loading assets...");
        Usmap mappings = new(mapPath);
        List<Task<UAsset>> LoadTaskList = [];
        int completedLoads = 0;
        foreach(string ass in assetNames)
        {
            string path = ass.Contains("Table") || ass == "LevelTargetFilter" ? $"{unpackTablePath}/{ass}.uasset" : $"{unpackAIPath}/{ass}.uasset";
            LoadTaskList.Add( Task.Run(() => {
                UAsset asset = ReadUAsset(path, mappings);
                int count = Interlocked.Increment(ref completedLoads);
                progress?.Report(count * 40 / assetNames.Count);
                return asset;
            } ));
        }
        Task.WaitAll(LoadTaskList.ToArray());
        List<UAsset> assets = LoadTaskList.Select(task => task.Result).ToList();
        if (token.IsCancellationRequested) return;

        // Reset some temporary lists from previous runs
        BossesToPlaceOnceTemp = [];
        EffectsToAdd = [];

        // Create temporary boss lists to remove from during shuffle mode randomization
        foreach(KeyValuePair<string, string[]> kvp in EnemiesToPlaceOnce[EnemyRank.Boss])
        {
            BossesToPlaceOnceTemp.Add(kvp.Key, []);
            foreach(string st in kvp.Value)
            {
                List<string> temp = BossesToPlaceOnceTemp[kvp.Key].ToList();
                temp.Add(st);
                BossesToPlaceOnceTemp[kvp.Key] = temp.ToArray();
            }
        }
        // Exclude Mann and Scarlet if configured
        if(!includeMann) {
            RemoveFromDict(BossesToPlaceOnceTemp, "Mann", "");
            EnemyCategoriesToPlace[EnemyRank.Boss] = EnemyCategoriesToPlace[EnemyRank.Boss].Where(val => val != "Mann").ToArray();
        }
        if(!includeScarlet || !dlcPresent) {
            RemoveFromDict(BossesToPlaceOnceTemp, "Scarlet", "");
            EnemyCategoriesToPlace[EnemyRank.Boss] = EnemyCategoriesToPlace[EnemyRank.Boss].Where(val => val != "Scarlet").ToArray();
        }

        // Log important settings for redoing the seed
        Log("----------------------------------------------------------");
        Log("Used settings");
        Log("----------------------------------------------------------");
        Log($"Seed: {seed}");
        Log($"Include Mann: {includeMann}");
        Log($"Include Scarlet: {includeScarlet && dlcPresent}");
        Log($"Place duplicate bosses in optional locations: {tryPlaceDuplicatesForAvoidableFights}");
        Log($"Prevent bosses requiring gun before gun unlock: {preventGunBossesBeforeXion}");
        Log("----------------------------------------------------------");

        // Group common parameters into records
        var assetGroup = new AssetGroup(
            Characters: assets[0],
            SpawnEvents: assets[1],
            LevelTargetFilters: assets[3],
            EventActorEffects: assets[4],
            Conditions: assets[5],
            Effects: assets[6]
        );
        var assetsNG = new AssetGroup(
            Characters: assets[0],
            SpawnEvents: assets[2],
            LevelTargetFilters: assets[3],
            EventActorEffects: assets[4],
            Conditions: assets[5],
            Effects: assets[6]
        );
        var soundAssets = new SoundAssetGroup(
            SoundEvents: assets[13],
            SoundEventLevelSequences: assets[15]
        );

        // Make modifications
        if(shuffleNPCAppearances) ShuffleNPCAppearances(assets[0]);
        FindEffects(assets[6]);
        ParseSoundEvents(soundAssets);
        Log("Randomizing enemies...");
        RandomizeSpawns(assetGroup, assets[14], soundAssets, rndCategory, rndAlias, true);
        Log("Randomizing NG+ enemies...");
        RandomizeSpawns(assetGroup, assets[14], soundAssets, rndCategory, rndAlias, false);
        RandomizeBossSummons(assetGroup, rndCategory, rndAlias);
        AddEffects(assets[6]);
        ModifyCharacterMoves(assets[7]);
        ModifySkillActiveSteps(assets[8]);
        ModifyZoneEvents(assets[9]);
        ModifyZoneTriggers(assets[10]);
        ModifyEventTheaters(assets[11]);
        ModifyAI(assets[12]);
        ModifyVanillaCharacters(assets[0]);
        //Check(assets[6]);
        if (token.IsCancellationRequested) return;

        // Save modified uassets
        Log("Saving changes...");
        List<Task> SaveTaskList = [];
        int i = 0;
        int completedSaves = 0;
        foreach(string ass in assetNames)
        {
            int index = i;  // Important reassignment in this scope for async tasks!
            string writePath = ass.Contains("Table") || ass == "LevelTargetFilter" ? $"{repackTablePath}/{ass}.uasset" : $"{repackAIPath}/{ass}.uasset";
            SaveTaskList.Add(Task.Run(() => {
                SaveUAsset(assets[index], writePath);
                int count = Interlocked.Increment(ref completedSaves);
                progress?.Report(40 + count * 60 / assetNames.Count);
            }));
            i++;
        }
        Task.WaitAll(SaveTaskList.ToArray());
        if (token.IsCancellationRequested) return;

        // Repack modified uassets, convert to game-ready zen format using retoc and move the resulting mod files to the mods folder
        if(noSeed) seed = 0;
        await RetocToZen();
    }

    public record AssetGroup(
        UAsset Characters,
        UAsset SpawnEvents,
        UAsset LevelTargetFilters,
        UAsset EventActorEffects,
        UAsset Conditions,
        UAsset Effects
    );

    public record SoundAssetGroup(
        UAsset SoundEvents,
        UAsset SoundEventLevelSequences
    );

    static void RandomizeSpawns(AssetGroup assets, UAsset achievementsAsset, SoundAssetGroup soundAssets, Random rndCategory, Random rndAlias, bool includeBosses)
    {
        DataTableExport spawnEventsTable = (DataTableExport)assets.SpawnEvents.Exports[0];
        List<StructPropertyData> spawnEvents = spawnEventsTable.Table.Data;
        DataTableExport charactersTable = (DataTableExport)assets.Characters.Exports[0];
        List<StructPropertyData> characters = charactersTable.Table.Data;

        // Replace regular enemies and collect boss spawn indices
        int x = -1;
        foreach(StructPropertyData row in spawnEvents)
        {
            x++;
            RandomizeSpawn(assets, achievementsAsset, soundAssets, rndCategory, rndAlias, false, row, characters, x);
        }
        // Replace bosses in a predetermined order so spawns with restrictions can be processed first
        // This step is skipped for the second function execution for NG+ spawn events
        if(includeBosses)
        {
            foreach(KeyValuePair<string, int> kvp in BossSpawnIndices)
            {
                if(kvp.Value == 0)
                {
                    Log($"ERROR: Boss spawn {kvp.Key} has no documented index");
                    return;
                }
                RandomizeSpawn(assets, achievementsAsset, soundAssets, rndCategory, rndAlias, true, spawnEvents[kvp.Value], characters, x);
            }
        }
    }

    static void RandomizeSpawn(AssetGroup assets, UAsset achievementsAsset, SoundAssetGroup soundAssets, Random rndCategory, Random rndAlias, bool placeBosses, StructPropertyData spawn, List<StructPropertyData> characters, int x)
    {
        ArrayPropertyData characterAliasArray = (ArrayPropertyData)spawn["CharacterAlias"];
        if(characterAliasArray.Value == null || characterAliasArray.Value.Length < 1) return;
        NamePropertyData characterAlias = (NamePropertyData)characterAliasArray.Value[0];
        string enemyName = characterAlias.Value.ToString();
        string spawnEventName = spawn.Name.Value.ToString();

        // Skip final Raven hologram. Replacing this spawn leads to the game crashing during the cutscene
        if(spawnEventName == "WLA_10_E_CharS")
        {
            // The name of the row does not have the number in it so we have to check the SpawnPointName property
            if(((NamePropertyData)spawn["SpawnPointName"]).Value.ToString() == "WLA_10_E_CharS_252") return;
        }
        // Skip ending cutscene version of ElderPhase1 because it breaks Mann, Scarlet and possibly others
        if(spawnEventName == "Nest_10_E_CharS_007") return;

        // Determine enemy rank
        EnemyRank rank;
        if(EnemiesToReplace[EnemyRank.Animal].Any(enemyName.Contains)) rank = EnemyRank.Animal;
        else if(EnemiesToReplace[EnemyRank.Normal].Any(enemyName.Contains)) rank = EnemyRank.Normal;
        else if(EnemiesToReplace[EnemyRank.Boss].Any(enemyName.Contains)) rank = EnemyRank.Boss;
        else return;

        // For the first execution of the function: Save boss spawn event indices for ordered replacement later
        if(!placeBosses && rank == EnemyRank.Boss)
        {
            //if(debugLogging) Log($"Found boss: {spawnEventName} => {x}");
            BossSpawnIndices[spawnEventName] = x;
            return;
        }
        // For the second execution only replace bosses
        if(placeBosses && rank != EnemyRank.Boss) return;

        // Ignore spawn events in irrelevant zones
        NamePropertyData zone = (NamePropertyData)spawn["Zone"];
        if(zone.Value == null || RelevantZones.IndexOf(zone.Value.ToString()) == -1) return;
        string zoneName = zone.Value.ToString();
        if(customZoneNameRestriction != "" && !zone.Value.ToString().Contains(customZoneNameRestriction)) return;

        // Determine replacement enemy
        string replacementAlias = "";
        // Shufflebosses is currently forced to always be enabled regardless of UI choice
        if((shuffleBosses || true) && rank == EnemyRank.Boss)
        {
            replacementAlias = PickShuffleBoss(enemyName, spawnEventName, rndCategory, rndAlias);
        }
        else{
            // Select random enemy from different category
            replacementAlias = PickRandomEnemy(enemyName, ((NamePropertyData)spawn["SpawnPointName"]).Value.ToString(), rank, rndCategory, rndAlias);
        }

        // Force specific enemy for testing
        if(forceReplacementEnemyName != "" && (forceReplacementForEvent == "" || forceReplacementForEvent == spawnEventName)) replacementAlias = forceReplacementEnemyName;
        // Only replace enemies of specific rank for testing (edit all the other events anyway so the enemies can still spawn when testing)
        if(customRankRestriction != null && rank != customRankRestriction) replacementAlias = enemyName;

        // Modify SoundEvents
        if(rank == EnemyRank.Boss) ModifySoundEvents(soundAssets, enemyName, replacementAlias, spawnEventName);

        // Clone and modify the replacement charactertable entry. This is necessary so we can have different scaling for each copy of an enemy. We could add some more checks to reduce some of the duplicate entries this produces but I don't think that's worth the effort
        string newEnemyName = ModifyEnemy(assets, enemyName, replacementAlias, characters, spawn, rndCategory, rndAlias, zoneName);

        //if(rank != EnemyRank.Boss && debugLogging) Log($"{incrementalID} | {spawnEventName}: {enemyName} => {replacementAlias}");
        // Log boss spawns and edit "achievements" related to some bosses
        if(rank == EnemyRank.Boss)
        {
            if(debugLogging) Log($"{incrementalID} | {spawnEventName}: {enemyName} => {replacementAlias}");
            if(!BossLocations.ContainsKey(replacementAlias)) BossLocations.Add(replacementAlias, zoneName);
            if (enemyName == "NST_M_ElderPhase2_01")
            {
                DataTableExport achievementsTable = (DataTableExport)achievementsAsset.Exports[0];
                foreach(StructPropertyData ach in achievementsTable.Table.Data)
                {
                    // Change target characterAlias for ElderPhase2 kill achievement because it is used as a sort of condition for triggering the ending
                    if(ach.Name.Value.ToString() == "Kill_Character_NST_M_ElderPhase2_01")
                    {
                        ((StrPropertyData)ach["ParamValue1"]).Value = FString.FromString(newEnemyName, Encoding.UTF8);
                    }
                }
            }
        }

        // Modify the spawn event to spawn the new custom character instead
        if(!keepVanilla) characterAlias.Value = FName.FromString(assets.SpawnEvents, newEnemyName);
    }

    static string PickShuffleBoss(string enemyName, string spawnEventName, Random rndCategory, Random rndAlias)
    {
        Dictionary<string, string[]> enemyShuffleDict = BossesToPlaceOnceTemp;

        // Count available categories with multiple entries (duplicate bosses)
        int duplicateCount = 0;
        foreach(KeyValuePair<string, string[]> kvp in enemyShuffleDict)
        {
            if(enemyName.Contains(kvp.Key)) continue;
            if(kvp.Value.Length < 2) continue;
            duplicateCount++;
        }
        
        // Make temporary list of categories to pick from
        List<string> tempBossCategories = [];
        foreach(KeyValuePair<string, string[]> kvp in enemyShuffleDict)
        {
            // Filter out the category of the enemy being replaced
            if(enemyName.Contains(kvp.Key)) continue;

            // Filter out bosses with manual placements for testing
            if(forceReplacementEnemyName != "" && forceReplacementForEvent != "" && spawnEventName != forceReplacementForEvent && kvp.Value.Length < 2 && forceReplacementEnemyName.Contains(kvp.Key)) continue;

            // Filter out bosses requiring the gun for spawnEvents before the gun unlock
            if(preventGunBossesBeforeXion && EnemyRequirements["GunRequired"].Any(kvp.Key.Contains) && spawnEventCategories["BeforeGun"].Any(spawnEventName.Contains)) continue;
            // Filter out bosses requiring the gun for the Marionette encounter which disables your gun
            if(EnemyRequirements["GunRequired"].Any(kvp.Key.Contains) && spawnEventCategories["NoGun"].Any(spawnEventName.Contains)) continue;
            // Filter out bosses that spawn clipping into the ground in certain spawns
            if(EnemyRequirements["DontPlaceInClippingSpawns"].Any(kvp.Key.Contains) && spawnEventCategories["GroundClipping"].Any(spawnEventName.Contains)) continue;

            // Filter out bosses that spawn destroyable projectiles for spawnEvents where they are likely to spawn out of bounds
            if(EnemyRequirements["LargeArena"].Any(kvp.Key.Contains) && spawnEventCategories["SmallArena"].Any(spawnEventName.Contains)) continue;

            // Filter out boss categories not containing duplicates for avoidable boss fights if enabled (until there's no more duplicates left to place)
            if(duplicateCount > 0 && tryPlaceDuplicatesForAvoidableFights && kvp.Value.Length < 2 && spawnEventCategories["AvoidableFight"].Any(spawnEventName.Contains)) continue;

            tempBossCategories.Add(kvp.Key);
        }
        // Fail-safe in case there were no valid categories remaining after filtering them
        if(tempBossCategories.Count < 1) tempBossCategories = enemyShuffleDict.Keys.ToList();

        // Pick category
        string replacementCategoryName = tempBossCategories.ElementAt(rndCategory.Next(tempBossCategories.Count));
        string[] replacementCategory = enemyShuffleDict[replacementCategoryName];

        // For duplicate bosses in optional boss encounters always place the less interesting variant of the boss
        string replacementAlias = "";
        if (forceReplacementEnemyName != "" && forceReplacementForEvent != "" && forceReplacementEnemyName.Contains(replacementCategoryName))
        {
            // Do not use the forceReplacementEnemy unless it is being forced for this spawnEvent
            if(replacementCategory.Length > 1)
            {
                replacementAlias = replacementCategory[0] == forceReplacementEnemyName ? replacementCategory[1] : replacementCategory[0];
            }
            else
            if(spawnEventName == forceReplacementForEvent) replacementAlias = replacementCategory[0];
            else Log("ERROR: Force replacement for event failed");
            
        }
        else if(tryPlaceDuplicatesForAvoidableFights && replacementCategory.Length > 1 && spawnEventCategories["AvoidableFight"].Any(spawnEventName.Contains))
        {
            replacementAlias = replacementCategory[0];
        }
        else
        {
            replacementAlias = replacementCategory[rndAlias.Next(replacementCategory.Length)];
        }

        // Remove selected enemy from the list and remove category if it's empty
        List<string> tempList = enemyShuffleDict[replacementCategoryName].ToList();
        tempList.Remove(replacementAlias);
        enemyShuffleDict[replacementCategoryName] = tempList.ToArray();
        if(enemyShuffleDict[replacementCategoryName].Length < 1) enemyShuffleDict.Remove(replacementCategoryName);
        return replacementAlias;
    }
    
    static string PickRandomEnemy(string originalName, string spawnEventName, EnemyRank rank, Random rndCategory, Random rndAlias)
    {
        // Pick a different enemy category
        List<string> tempCategories = [];
        foreach(string category in EnemyCategoriesToPlace[rank])
        {
            // Filter out the category of the enemy being replaced
            if(originalName.Contains(category)) continue;

            // Filter out bosses requiring the gun for spawnEvents before the gun unlock
            if(preventGunBossesBeforeXion && EnemyRequirements["GunRequired"].Any(category.Contains) && spawnEventCategories["BeforeGun"].Any(spawnEventName.Contains)) continue;
            // Filter out bosses requiring the gun for the Marionette encounter which disables your gun
            if(EnemyRequirements["GunRequired"].Any(category.Contains) && spawnEventCategories["NoGun"].Any(spawnEventName.Contains)) continue;
            // Filter out bosses that spawn clipping into the ground in certain spawns
            if(EnemyRequirements["DontPlaceInClippingSpawns"].Any(category.Contains) && spawnEventCategories["GroundClipping"].Any(spawnEventName.Contains)) continue;

            // Filter out bosses that spawn destroyable projectiles for spawnEvents where they are likely to spawn out of bounds
            if(EnemyRequirements["LargeArena"].Any(category.Contains) && spawnEventCategories["SmallArena"].Any(spawnEventName.Contains)) continue;

            // Filter out special conditions
            if(EnemyRequirements["DontPlaceInSpecialSpawns"].Any(category.Contains) && spawnEventCategories["SpecialSpawn"].Any(spawnEventName.Contains)) continue;
            
            // Filter out healing drones as summoned enemies
            if(spawnEventName.Contains("BOSS_SUMMON") && category == "BotSupporter") continue;

            tempCategories.Add(category);
        }
        string replacementCategory = tempCategories.ElementAt(rndCategory.Next(tempCategories.Count));

        // Pick a random enemy from the category
        List<string> tempEnemyList = [];
        foreach(string enemyAlias in EnemiesToPlace[rank]){
            if(enemyAlias.Contains(replacementCategory)) tempEnemyList.Add(enemyAlias);
        }
        int index = rndAlias.Next(tempEnemyList.Count);
        return tempEnemyList[index];
    }

    static string ModifyEnemy(AssetGroup assets, string characterAlias, string replacementAlias, List<StructPropertyData> characters, StructPropertyData spawnEvent, Random rndCategory, Random rndAlias, string zoneName)
    {
        incrementalID++;

        // Clone the enemy before modifying it
        StructPropertyData originalEnemy = new();
        StructPropertyData replacementEnemy = new();
        foreach(StructPropertyData ch in characters){
            if(ch.Name.Value.ToString() == characterAlias) originalEnemy = ch;
            if(ch.Name.Value.ToString() == replacementAlias) replacementEnemy = ch;
        }

        // Assign the new enemy a new name and a unique ID
        StructPropertyData newEnemy = (StructPropertyData)replacementEnemy.Clone();
        string vanillaEnemyName = newEnemy.Name.Value.ToString();
        string spawnEventName = spawnEvent.Name.Value.ToString();
        string newEnemyName = Regex.Replace(replacementAlias, @".*_M_", $"_M_{incrementalID}_");
        newEnemyName = zoneName.Replace("Zone_", "") + newEnemyName;
        ((UInt32PropertyData)newEnemy["ID"]).Value = incrementalID;

        // Keep some of the properties of the replaced enemy such as combat data and drop tables for balance reasons
        foreach(string property in EnemyPropertiesToRetain)
        {
            newEnemy[property].RawValue = originalEnemy[property].RawValue;
        }

        // Apply additional corrections to enemy combat stats (only for Animal and Normal ranks)
        ModifyCombatStats(newEnemy, characterAlias, zoneName);

        // HP and damage multipliers
        float tempMultiplier = vanillaEnemyName == "" ? hiveHPMultiplier : 1.0f;
        ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * enemyHPMultiplier);
        ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value = ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value * enemyAttackMultiplier;
        ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value = ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value * enemyAttackMultiplier;

        // Add ranged damage multipliers to enemies in ATL and AYL. Also check for Projectile2_Summon and M_Maelstrom for the function call from FindAndModifyEffects()
        ArrayPropertyData defaultEffectArray = (ArrayPropertyData)newEnemy["DefaultEffectArray"];
        if(spawnEventName.Contains("AYL_") || spawnEventName.Contains("Projectile2_Summon")){
            defaultEffectArray.Value = defaultEffectArray.Value.Append(new NamePropertyData { Value = FName.FromString(assets.Characters, "RangeAttackDamageReductionRate_AYL")}).ToArray();
        }
        else if(spawnEventName.Contains("ATL_") || spawnEventName.Contains("M_Maelstrom")){
            defaultEffectArray.Value = defaultEffectArray.Value.Append(new NamePropertyData { Value = FName.FromString(assets.Characters, "RangeAttackDamageReductionRate_ATL")}).ToArray();
        }

        // Randomize enemies summoned by other enemies (except when the summoner is already a summon of a boss)
        ArrayPropertyData effectAliasWhenZeroHPArray = (ArrayPropertyData)newEnemy["EffectAliasWhenZeroHPArray"];
        if (!zoneName.Contains("Summon_"))
        {
            if(defaultEffectArray.Value.Any(val => ((NamePropertyData)val).Value.ToString().Contains("Summon")))
            {
                ReplaceSummonEffect(assets, characters, spawnEvent, rndCategory, rndAlias, zoneName, defaultEffectArray);
            }
            else if(effectAliasWhenZeroHPArray != null && effectAliasWhenZeroHPArray.Value.Any(val => ((NamePropertyData)val).Value != null && ((NamePropertyData)val).Value.ToString().Contains("Summon")))
            {
                ReplaceSummonEffect(assets, characters, spawnEvent, rndCategory, rndAlias, zoneName, effectAliasWhenZeroHPArray);
            }
        }

        // Add barrier effect to Cocoon replacements
        if (characterAlias == "DEDA_M_Cocoon_01")
        {
            defaultEffectArray.Value = defaultEffectArray.Value.Append(new NamePropertyData { Value = FName.FromString(assets.Characters, "M_Cocoon_Barrier")}).ToArray();
        }

        // Reset spawn on zone reset - For testing. Enemies with SaveType Save will have their state written into the save file. This prevents rerandomizing enemies mid-playthrough without softlocking the game in many cases. Most enemies are spawned the moment you enter the zone so it's very unwieldy to test the game without changing the SaveType. (Exlude summon events for the call from FindAndModifyEffects())
        if(resetAllEnemySpawnsOnLoad && !zoneName.Contains("Summon"))
        {
            EnumPropertyData saveType = (EnumPropertyData)spawnEvent["SaveType"];
            if(saveType.Value.ToString() == "ESBZoneObjSaveType_Save") saveType.Value = FName.FromString(assets.SpawnEvents, "ESBZoneObjSaveType_ResetZone");

            // Special fix for Behemoth because it normally only spawns once when its quest is triggered
            EnumPropertyData spawnType = (EnumPropertyData)spawnEvent["SpawnType"];
            if(spawnEventName == "WLB_30_E_CharS_002")
            {
                spawnType.Value = FName.FromString(assets.SpawnEvents, "ESBSpawn_EnterZone");
            }
        }

        // Conditional fixes
        // --------------------------------------------------------------------------------------

        // Add immortality if required for a location-based cutscene. Otherwise remove immortality from certain bosses. This effect would usually be removed through a cutscene but we avoid several boss-specific cutscenes because they teleport you to arbitrary coordinates
        if(SpawnsRequiringImmortality.Contains(spawnEventName)){
            if(!defaultEffectArray.Value.Any(val => ((NamePropertyData)val).Value.ToString() == "Passive_Immortal"))
            {
                defaultEffectArray.Value = defaultEffectArray.Value.Append(new NamePropertyData { Value = FName.FromString(assets.Characters, "Passive_Immortal")}).ToArray();
            }
        }
        else if(BossesWithImmortality.Contains(vanillaEnemyName))
        {
            defaultEffectArray.Value = defaultEffectArray.Value.Where(val => val.ToString() != "Passive_Immortal").ToArray();
        }

        // Remove special finisher stances from bosses (triggers a specific cutscene on defeat)
        ArrayPropertyData stanceAliasArray = (ArrayPropertyData)newEnemy["StanceAliasArray"];
        if(BossesWithFinishStance.Contains(vanillaEnemyName))
        {
            stanceAliasArray.Value = stanceAliasArray.Value.Where(val => !val.ToString().Contains("_Finish")).ToArray();
        }

        // Add certain default effects to enemies in specific spawn locations
        if(SpawnsWithEffects.ContainsKey(spawnEventName))
        {
            foreach(string effect in SpawnsWithEffects[spawnEventName])
            {
                defaultEffectArray.Value = defaultEffectArray.Value.Append(new NamePropertyData { Value = FName.FromString(assets.Characters, effect)}).ToArray();
            }
        }

        // Remove effects from Abaddon 2 spawn event
        if(spawnEventName == "WLB_50_E_CharS_001")
        {
            ArrayPropertyData spawnEffectList = (ArrayPropertyData)spawnEvent["SpawnEffectList"];
            spawnEffectList.Value = spawnEffectList.Value.Where(val => !val.ToString().Contains("BlockAI_Infinite") && !val.ToString().Contains("M_OpenerWasteland_Phase1Dispel")).ToArray();

            // Prevent the eventActorEffect that puts the phase1 effect on the boss. This is triggered through the intro cutscene
            DataTableExport eventActorEffectsTable = (DataTableExport)assets.EventActorEffects.Exports[0];
            List<StructPropertyData> eventActorEffects = eventActorEffectsTable.Table.Data;
            foreach(StructPropertyData row in eventActorEffects)
            {
                if(row.Name.Value.ToString().Contains("WLB_50"))
                {
                    NamePropertyData actorEffectAlias = (NamePropertyData)row["ActorEffectAlias"];
                    if(actorEffectAlias.Value != null && actorEffectAlias.Value.ToString() == "M_OpenerWasteland_Phase1")
                    {
                        actorEffectAlias.Value = FName.FromString(assets.EventActorEffects, "BlockAI_Dispel");
                    }
                }
            }
        }

        // RoyalGuard HP & Shield reduction because the fight doesn't deserve to be that long
        if(vanillaEnemyName.Contains("RoyalGuardFemale"))
        {
            ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * 0.5F, 0);
            ((IntPropertyData)newEnemy["MaxShield"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxShield"]).Value * 0.5F, 0);
        }

        // RoyalGuard replacement HP & Shield increase because the fight should be longer
        if(spawnEventName == "WLA_30_E_CharS_025" || spawnEventName == "WLB_10_E_CharS_037")
        {
            ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * 2.0F, 0);
            ((IntPropertyData)newEnemy["MaxShield"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxShield"]).Value * 2.0F, 0);
        }

        // Fix Tachy replacement problems: The death cutscene does not trigger and the quest does not complete
        if(spawnEventName == "ME_06_E_CharS_001")
        {
            // Add Tachy on-death cutscene trigger to the spawn because it's normally tied to a finisher move that doesn't work with replacement bosses
            ArrayPropertyData eventOnDead = (ArrayPropertyData)spawnEvent["EventOnDead"];
            eventOnDead.Value = eventOnDead.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "CUSTOM_Tachy_Die")}).ToArray();

            // Replace the target of the quest filter so the kill quest can be completed
            DataTableExport levelTargetFiltersTable = (DataTableExport)assets.LevelTargetFilters.Exports[0];
            List<StructPropertyData> levelTargetFilters = levelTargetFiltersTable.Table.Data;
            foreach(StructPropertyData row in levelTargetFilters)
            {
                if(row.Name.Value.ToString() == "Epic_06_LevelTargetFilter_001")
                {
                    ((NamePropertyData)row["TargetAlias"]).Value = FName.FromString(assets.LevelTargetFilters, newEnemyName);
                }
            }
        }

        // Fix Elder Phase 2 problems: Phase changes don't trigger
        // Also scale down the damage numbers because ElderPhase2 normally has reduced damage compared to other bosses in late game
        if(vanillaEnemyName == "NST_M_ElderPhase2_01")
        {
            ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value = ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value * 0.855f;
            ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value = ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value * 0.855f;

            // Change levelTargetFilter to target the new spawn event so the phase change conditions are functional
            DataTableExport levelTargetFiltersTable = (DataTableExport)assets.LevelTargetFilters.Exports[0];
            List<StructPropertyData> levelTargetFilters = levelTargetFiltersTable.Table.Data;
            foreach(StructPropertyData row in levelTargetFilters)
            {
                if(row.Name.Value.ToString() == "Nest_10_LevelTargetFilter_004")
                {
                    ((NamePropertyData)row["EventSpawnAlias"]).Value = FName.FromString(assets.LevelTargetFilters, spawnEventName);
                }
            }

            // Add conditional triggers to spawn event
            ArrayPropertyData ConditionsTrigger = (ArrayPropertyData)spawnEvent["ConditionsTrigger"];
                ConditionsTrigger.Value = ConditionsTrigger.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Nest_10_Condition_020")}).ToArray();
                ConditionsTrigger.Value = ConditionsTrigger.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Nest_10_Condition_020")}).ToArray();
                ConditionsTrigger.Value = ConditionsTrigger.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Nest_10_Condition_025")}).ToArray();
            ArrayPropertyData ConditionTriggerEvent = (ArrayPropertyData)spawnEvent["ConditionTriggerEvent"];
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Nest_10_E_EnvC_009")}).ToArray();
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Nest_10_E_Seq_003")}).ToArray();
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Nest_10_E_Seq_004")}).ToArray();
            ArrayPropertyData ConditionTriggerRunType = (ArrayPropertyData)spawnEvent["ConditionTriggerRunType"];
                ConditionTriggerRunType.Value = ConditionTriggerRunType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Once")}).ToArray();
                ConditionTriggerRunType.Value = ConditionTriggerRunType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Once")}).ToArray();
                ConditionTriggerRunType.Value = ConditionTriggerRunType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Repeat")}).ToArray();
            ArrayPropertyData ConditionTriggerExecType = (ArrayPropertyData)spawnEvent["ConditionTriggerExecType"];
                ConditionTriggerExecType.Value = ConditionTriggerExecType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_RunTime")}).ToArray();
                ConditionTriggerExecType.Value = ConditionTriggerExecType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_RunTime")}).ToArray();
                ConditionTriggerExecType.Value = ConditionTriggerExecType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_ToTrue")}).ToArray();
        }

        // Fix ExoSuit problems: Becomes unresponsive when replacing one of the Elder Phases
        if(vanillaEnemyName == "NST_M_ExoSuit_01")
        {
            // Remove tribe override logic which turns the character from a Monster into an NPC when refusing to take Adam's hand
            ((ArrayPropertyData)newEnemy["ConditionList_OverrideTribe"]).Value = [];
            ((ArrayPropertyData)newEnemy["ConditionList_OverrideTribe"]).IsZero = true;
            ((NamePropertyData)newEnemy["OverrideTribe"]).Value = null;
            ((NamePropertyData)newEnemy["OverrideTribe"]).IsZero = true;
        }

        // Fix Elder Phase 1 replacement problems: Unknown, pre-emptive fix
        // Also scale HP & Shield up
        if(spawnEventName == "Nest_10_E_CharS_003")
        {
            // Change levelTargetFilter to target the new enemy
            DataTableExport levelTargetFiltersTable = (DataTableExport)assets.LevelTargetFilters.Exports[0];
            List<StructPropertyData> levelTargetFilters = levelTargetFiltersTable.Table.Data;
            foreach(StructPropertyData row in levelTargetFilters)
            {
                if(row.Name.Value.ToString() == "Nest_10_LevelTargetFilter_007")
                {
                    ((NamePropertyData)row["TargetAlias"]).Value = FName.FromString(assets.LevelTargetFilters, newEnemyName);
                }
            }

            // Increase HP somewhat so the boss is not too easy. Untested, might need further tweaking
            ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * 2.0F, 0);
            ((IntPropertyData)newEnemy["MaxShield"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxShield"]).Value * 2.5F, 0);
        }

        // Fix Elder Phase 2 replacement problems: Unknown, pre-emptive fix
        // Also scale up the damage
        if(spawnEventName == "Nest_10_E_CharS_006")
        {
            ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value = 1710.0f;
            ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value = 1710.0f;

            // Change levelTargetFilter to target the new enemy
            DataTableExport levelTargetFiltersTable = (DataTableExport)assets.LevelTargetFilters.Exports[0];
            List<StructPropertyData> levelTargetFilters = levelTargetFiltersTable.Table.Data;
            foreach(StructPropertyData row in levelTargetFilters)
            {
                if(row.Name.Value.ToString() == "Nest_10_LevelTargetFilter_008")
                {
                    ((NamePropertyData)row["TargetAlias"]).Value = FName.FromString(assets.LevelTargetFilters, newEnemyName);
                }
            }
        }

        // Fix Exosuit replacement problems: Unknown, pre-emptive fix
        if(spawnEventName == "Nest_10_E_CharS_004")
        {
            // Change levelTargetFilter to target the new enemy
            DataTableExport levelTargetFiltersTable = (DataTableExport)assets.LevelTargetFilters.Exports[0];
            List<StructPropertyData> levelTargetFilters = levelTargetFiltersTable.Table.Data;
            foreach(StructPropertyData row in levelTargetFilters)
            {
                if(row.Name.Value.ToString() == "Nest_10_LevelTargetFilter_006")
                {
                    ((NamePropertyData)row["TargetAlias"]).Value = FName.FromString(assets.LevelTargetFilters, newEnemyName);
                }
            }
        }

        // Fix Mann problems: Cutscenes teleport the player out of bounds and phase changes don't trigger
        if(vanillaEnemyName == "CHAL_XION_M_Mann_01")
        {
            // Change levelTargetFilter to target the new spawn event so the HP conditions for the phase changes are functional
            DataTableExport levelTargetFiltersTable = (DataTableExport)assets.LevelTargetFilters.Exports[0];
            List<StructPropertyData> levelTargetFilters = levelTargetFiltersTable.Table.Data;
            foreach(StructPropertyData row in levelTargetFilters)
            {
                if(row.Name.Value.ToString() == "Xion_Boss_Mann_LevelTargetFilter_001")
                {
                    ((NamePropertyData)row["SpawnPointName"]).Value = FName.FromString(assets.LevelTargetFilters, spawnEventName);
                }
            }

            // Change the target tag of the eventActorEffects to the tag of the spawnEvent - Required for the change to phase 2 to work
            // Modifying the tag of the spawnEvent would lead to issues with logic from the original arena (like intro cutscenes)
            DataTableExport eventActorEffectsTable = (DataTableExport)assets.EventActorEffects.Exports[0];
            List<StructPropertyData> eventActorEffects = eventActorEffectsTable.Table.Data;
            List<StructPropertyData> newEventActorEffects = [];
            foreach(StructPropertyData row in eventActorEffects)
            {
                if(row.Name.Value.ToString().Contains("Xion_Boss_Mann"))
                {
                    NamePropertyData tagName = (NamePropertyData)row["TargetTagName"];
                    if(tagName.Value != null && tagName.Value.ToString() == "M_Mann")
                    {
                        // Clone them for each spawn so we can have more than one copy of the boss. But this also requires cloning the conditionGroup, leveltargetfilter, conditions and zoneEvents
                        StructPropertyData eventActorClone = row;
                        //StructPropertyData eventActorClone = (StructPropertyData)row.Clone();
                        //((UInt32PropertyData)eventActorClone["ID"]).Value = incrementalEventActorEffectID;
                        //eventActorClone.Name = FName.FromString(EventActorEffects, $"{incrementalEventActorEffectID}_{row.Name.Value}_{spawnEventName}");
                        NamePropertyData newActorTag = (NamePropertyData)eventActorClone["TargetTagName"];
                        newActorTag.Value = FName.FromString(assets.EventActorEffects, ((NamePropertyData)spawnEvent["TagName"]).Value.ToString());
                        //newEventActorEffects.Add(eventActorClone);

                        //eventActorEffects.Add(eventActorClone);
                        incrementalEventActorEffectID++;
                    }
                }
            }
            foreach(StructPropertyData eff in newEventActorEffects) eventActorEffects.Add(eff);

            // Add conditional trigger for phase 2 to the spawn event
            ArrayPropertyData ConditionsTrigger = (ArrayPropertyData)spawnEvent["ConditionsTrigger"];
                ConditionsTrigger.Value = ConditionsTrigger.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Xion_Boss_Mann_Condition_002")}).ToArray();
            ArrayPropertyData ConditionTriggerEvent = (ArrayPropertyData)spawnEvent["ConditionTriggerEvent"];
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "Xion_Boss_Mann_E_ActorEff_006")}).ToArray();
            ArrayPropertyData ConditionTriggerRunType = (ArrayPropertyData)spawnEvent["ConditionTriggerRunType"];
                ConditionTriggerRunType.Value = ConditionTriggerRunType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Once")}).ToArray();
            ArrayPropertyData ConditionTriggerExecType = (ArrayPropertyData)spawnEvent["ConditionTriggerExecType"];
                ConditionTriggerExecType.Value = ConditionTriggerExecType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_RunTime")}).ToArray();
        }

        // Fix Scarlet problems: Cutscenes teleport the player out of bounds and phase changes don't trigger
        if(vanillaEnemyName == "CHAL_M_Scarlet_01")
        {
            // Remove levelTargetFilter from phase 2 HP condition
            DataTableExport conditionsTable = (DataTableExport)assets.Conditions.Exports[0];
            List<StructPropertyData> conditions = conditionsTable.Table.Data;
            foreach(StructPropertyData row in conditions)
            {
                if(row.Name.Value.ToString() == "NK_Boss_Scarlet_Condition_001")
                {
                    ((StrPropertyData)row["CustomStr01"]).Value = FString.FromString(null, Encoding.UTF8);
                    ((StrPropertyData)row["CustomStr01"]).IsZero = true;
                }
            }

            // Change the target tag of the eventActorEffects to the tag of the spawnEvent - Required for the change to phase 2 to work
            // Modifying the tag of the spawnEvent would lead to issues with logic from the original arena (like intro cutscenes)
            DataTableExport eventActorEffectsTable = (DataTableExport)assets.EventActorEffects.Exports[0];
            List<StructPropertyData> eventActorEffects = eventActorEffectsTable.Table.Data;
            foreach(StructPropertyData row in eventActorEffects)
            {
                if(row.Name.Value.ToString().Contains("NK_Boss_Scarlet"))
                {
                    NamePropertyData tagName = (NamePropertyData)row["TargetTagName"];
                    if(tagName.Value != null && tagName.Value.ToString() == "M_Scarlet")
                    {
                        StructPropertyData eventActorClone = row;
                        // Clone them for each spawn so we can have more than one - But there's more work to be done for that...
                        //StructPropertyData eventActorClone = (StructPropertyData)row.Clone();
                        //((UInt32PropertyData)eventActorClone["ID"]).Value = incrementalEventActorEffectID;
                        //eventActorClone.Name = FName.FromString(EventActorEffects, $"{incrementalEventActorEffectID}_{row.Name.Value}_{spawnEventName}");
                        NamePropertyData newActorTag = (NamePropertyData)row["TargetTagName"];
                        newActorTag.Value = FName.FromString(assets.EventActorEffects, ((NamePropertyData)spawnEvent["TagName"]).Value.ToString());

                        //eventActorEffects.Add(eventActorClone);
                        incrementalEventActorEffectID++;
                    }
                }
            }

            // Add conditional triggers for phase 2 to the spawn event (no theater events)
            ArrayPropertyData ConditionsTrigger = (ArrayPropertyData)spawnEvent["ConditionsTrigger"];
                ConditionsTrigger.Value = ConditionsTrigger.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "NK_Boss_Scarlet_Condition_001")}).ToArray();
                ConditionsTrigger.Value = ConditionsTrigger.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "NK_Boss_Scarlet_Condition_001")}).ToArray();
            ArrayPropertyData ConditionTriggerEvent = (ArrayPropertyData)spawnEvent["ConditionTriggerEvent"];
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "NK_Boss_Scarlet_E_ActorEff_003")}).ToArray();
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "NK_Boss_Scarlet_E_ActorEff_006")}).ToArray();
            ArrayPropertyData ConditionTriggerRunType = (ArrayPropertyData)spawnEvent["ConditionTriggerRunType"];
                ConditionTriggerRunType.Value = ConditionTriggerRunType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Once")}).ToArray();
                ConditionTriggerRunType.Value = ConditionTriggerRunType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Once")}).ToArray();
            ArrayPropertyData ConditionTriggerExecType = (ArrayPropertyData)spawnEvent["ConditionTriggerExecType"];
                ConditionTriggerExecType.Value = ConditionTriggerExecType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_RunTime")}).ToArray();
                ConditionTriggerExecType.Value = ConditionTriggerExecType.Value.Append(new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_RunTime")}).ToArray();
        }

        // Set meshscale to 1.3 for SkullJuggernaut
        if(vanillaEnemyName == "UME_M_SkullJuggernaut_01") ((FloatPropertyData)newEnemy["MeshScale"]).Value = 1.3F;
        // Set meshscale to 1.2 for Behemoth
        if(vanillaEnemyName == "WLB_M_Behemoth_01") ((FloatPropertyData)newEnemy["MeshScale"]).Value = 1.2F;
        // Set meshscale to 1.1 for RoyalGuardFemale
        if(vanillaEnemyName.Contains("M_RoyalGuardFemale_01")) ((FloatPropertyData)newEnemy["MeshScale"]).Value = 1.1F;

        // Modify Belial 1 replacement
        if(spawnEventName == "SE_04_E_CharS_001")
        {
            // Reduce HP a bit since Belial normally escapes at 70% (but don't reduce it that much)
            ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * 0.8F, 0);
        }

        // Fix Belial 2 replacement problems: Spawns invisible, spawns inactive and triggers problematic cutscenes
        if(spawnEventName == "SE_06_E_CharS_001")
        {
            ((ArrayPropertyData)spawnEvent["ConditionsTrigger"]).Value = [];
            ((ArrayPropertyData)spawnEvent["ConditionTriggerEvent"]).Value = [];
            ((ArrayPropertyData)spawnEvent["ConditionTriggerRunType"]).Value = [];
            ((ArrayPropertyData)spawnEvent["ConditionTriggerExecType"]).Value = [];
            ((ArrayPropertyData)spawnEvent["EventOnSpawning"]).Value = [];
            // These effects are normally removed by the entry cutscene but the cutscene also somehow breaks the replacement's animations so I've prevented it from triggering
            ((BoolPropertyData)spawnEvent["bHidden"]).Value = false;
            ((BoolPropertyData)spawnEvent["bSpawnToActive"]).Value = true;
            // Triple HP and shield since Belial 2 normally heals itself twice
            ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * 3.0F, 0);
            ((IntPropertyData)newEnemy["MaxShield"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxShield"]).Value * 3.0F, 0);
        }

        // Reduce Belial 2 HP because he heals twice
        if(vanillaEnemyName == "SE_M_WeaponMasterA_01")
        {
            ((IntPropertyData)newEnemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)newEnemy["MaxHP"]).Value * 0.45F, 0);
        }

        // Fix SkullJuggernaut replacement problems: Spawns invisible, spawns inactive and triggers problematic cutscenes
        if(spawnEventName == "ME_05_E_CharS_017")
        {
            // These effects are normally removed by the entry cutscene but the cutscene always changes the meshScale of the replacement to 1.3 so I removed it
            ArrayPropertyData spawnEffectList = (ArrayPropertyData)spawnEvent["SpawnEffectList"];
            spawnEffectList.Value = spawnEffectList.Value.Where(val => !val.ToString().Contains("M_Common_Stealth")).ToArray();;
            ((BoolPropertyData)spawnEvent["bHidden"]).Value = false;
            ((BoolPropertyData)spawnEvent["bSpawnToActive"]).Value = true;
        }

        // Fix Raven replacement problems: Phase 2 cutscene breaks combat animations
        if(spawnEventName == "WLA_10_E_CharS" && ((NamePropertyData)spawnEvent["SpawnPointName"]).Value.ToString() == "WLA_10_E_CharS_156")
        {
            ArrayPropertyData ConditionsTrigger = (ArrayPropertyData)spawnEvent["ConditionsTrigger"];
                ConditionsTrigger.Value = ConditionsTrigger.Value.Where(val => !val.ToString().Contains("WLA_10_Condition_001")).ToArray();
            ArrayPropertyData ConditionTriggerEvent = (ArrayPropertyData)spawnEvent["ConditionTriggerEvent"];
                ConditionTriggerEvent.Value = ConditionTriggerEvent.Value.Where(val => !val.ToString().Contains("WLA_10_E_Theater_006")).ToArray();
            ArrayPropertyData ConditionTriggerRunType = (ArrayPropertyData)spawnEvent["ConditionTriggerRunType"];
                ConditionTriggerRunType.Value = [ new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerRunType_Once")} ];
            ArrayPropertyData ConditionTriggerExecType = (ArrayPropertyData)spawnEvent["ConditionTriggerExecType"];
                ConditionTriggerExecType.Value = [ new NamePropertyData { Value = FName.FromString(assets.SpawnEvents, "ESBConditionTriggerExecType_RunTime")} ];
        }

        // Reduce Stalker damage numbers because in vanilla he has lower damage compared to other bosses close to him
        if (vanillaEnemyName.Contains("Sawshark"))
        {
            ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value = ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value * 0.8f;
            ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value = ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value * 0.8f;
        }

        // Increase Stalker replacement damage numbers because Stalker has lower damage by default
        if (characterAlias.Contains("Sawshark"))
        {
            ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value = ((FloatPropertyData)newEnemy["PhysicAttackPower"]).Value * 1.25f;
            ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value = ((FloatPropertyData)newEnemy["RangeAttackPower"]).Value * 1.25f; 
        }

        // Block AI for testing
        if(blockAIForTesting)
        {
            defaultEffectArray.Value = defaultEffectArray.Value.Append(new NamePropertyData { Value = FName.FromString(assets.Characters, "BlockAI_Infinite")}).ToArray();
        }

        // Save cloned enemy under new name
        newEnemy.Name = FName.FromString(assets.Characters, newEnemyName);
        characters.Add(newEnemy);
        return newEnemyName;
    }

    static void ModifyCombatStats(StructPropertyData enemy, string previousAlias, string zoneName)
    {
        string rank = ((NamePropertyData)enemy["Rank"]).Value.ToString();
        string enemyName = enemy.Name.Value.ToString();
        List<string> combatStatNames = [
            "MaxHP",
            "MaxShield",
            "PhysicAttackPower",
            "RangeAttackPower",
            "ShieldAttackPower",
            "ShieldBlock",
            "DamageReductionPerShieldBock"
        ];

        // Ignore bosses, elites and GrubDashWithBoss (pseudo-elite)
        if(rank == "Boss" || rank == "Elite" || enemyName == "DEDA_M_GrubDashWithBoss_01") return;

        // Make zone names consistent
        if(zoneName.Contains("DED") && !zoneName.Contains("DED40")) zoneName = "DED";
        if(zoneName.Contains("DED40")) zoneName = "DED40";
        zoneName = zoneName.Replace("Zone_", "").Replace("Summon_", "");
        zoneName = Regex.Replace(zoneName, @"_.*", "");
        if(zoneName == "Nest" || zoneName == "Xion") zoneName = "SE";
        // Circumvent Raven being considered a WLA spawn
        if(previousAlias == "NST_M_Raven_01") zoneName = "SE";

        // Get the average stats for the rank of the replacement enemy in the placement zone
        List<float> statList = AverageEnemyStats[rank][zoneName];
        for(int x = 0; x < combatStatNames.Count; x++)
        {
            if(x < 2) ((IntPropertyData)enemy[combatStatNames[x]]).Value = (int)statList[x];
            else ((FloatPropertyData)enemy[combatStatNames[x]]).Value = statList[x];
        }

        // Apply stat multipliers for specific enemy types
        string matchedCategory = EnemyStatMultipliers.Keys.FirstOrDefault(enemyName.Contains);
        if (matchedCategory != null)
        {
            List<float> statMultipliers = EnemyStatMultipliers[matchedCategory];

            for(int x = 0; x < combatStatNames.Count; x++)
            {
                if(x < 2)
                {
                    var stat = (IntPropertyData)enemy[combatStatNames[x]];
                    stat.Value = (int)Math.Round(stat.Value * statMultipliers[x]);
                }
                else
                {
                    var stat = (FloatPropertyData)enemy[combatStatNames[x]];
                    stat.Value *= statMultipliers[x];
                }
            }
        }

        // Apply additional multipliers when replacing special StatueA_02 variants (need testing to see if this is a good idea or not)
        if(previousAlias.Contains("StatueA") && previousAlias.Contains("_02"))
        {
            ((IntPropertyData)enemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)enemy["MaxHP"]).Value * 2.0f);
            ((IntPropertyData)enemy["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)enemy["MaxShield"]).Value * 1.12f);
            ((FloatPropertyData)enemy["PhysicAttackPower"]).Value = ((FloatPropertyData)enemy["PhysicAttackPower"]).Value * 1.7f;
            ((FloatPropertyData)enemy["PhysicAttackPower"]).Value = ((FloatPropertyData)enemy["RangeAttackPower"]).Value * 1.7f;
            ((FloatPropertyData)enemy["PhysicAttackPower"]).Value = ((FloatPropertyData)enemy["ShieldAttackPower"]).Value * 1.08f;
        }

    }

    static void ReplaceSummonEffect(AssetGroup assets, List<StructPropertyData> characters, StructPropertyData spawnEvent, Random rndCategory, Random rndAlias, string zoneName, ArrayPropertyData characterEffectArray)
    {
        DataTableExport table = (DataTableExport)assets.Effects.Exports[0];
        List<StructPropertyData> effects = table.Table.Data;

        foreach(NamePropertyData effect in characterEffectArray.Value)
        {
            string effectName = effect.Value.ToString();
            if(effectName.Contains("900")) effectName = effectName.Substring(9);
            if(!effectName.Contains("Summon")) continue;
            if(!RelevantSummonEffectIndices.ContainsKey(effectName)) {
                Log($"Warning: Summon effect {effectName} was required before being indexed");
                continue;
            }
            incrementalEffectID++;

            // Replace effect name in the enemy effect list (or effect chain effect list for BotUpperBody)
            string newEffectName = $"{incrementalEffectID}_{effectName}";
            if(effectName == "M_Bot_SummonBotUpperBody") effect.Value = FName.FromString(assets.Effects, newEffectName);
            else effect.Value = FName.FromString(assets.Characters, newEffectName);

            // Clone original summon effect
            StructPropertyData originalEffect = effects[RelevantSummonEffectIndices[effectName]];
            StructPropertyData newEffect = (StructPropertyData)originalEffect.Clone();
            newEffect.Name = FName.FromString(assets.Effects, newEffectName);
            ((UInt32PropertyData)newEffect["ID"]).Value = incrementalEffectID;

            // Randomize summoned enemies (one actionValue per summon)
            bool chainSummonEffect = true;
            for(int x = 1; x < 6; x++)
            {
                StrPropertyData actionValue = (StrPropertyData)newEffect[$"ActionValue{x}"];
                if(actionValue.Value == null) continue;
                chainSummonEffect = false;
                string actionValueStr = actionValue.Value.ToString();

                EnemyRank rank = effectName.Contains("Skulling_Summon") ? EnemyRank.Normal : EnemyRank.Animal;
                string previousAlias = Regex.Replace(actionValueStr.Split("{\"CharacterAlias\":\"")[1], "\".*", $"");
                string replacementAlias = PickRandomEnemy(previousAlias, "SUMMON", rank, rndCategory, rndAlias);
                string newEnemyName = ModifyEnemy(assets, previousAlias, replacementAlias, characters, spawnEvent, rndCategory, rndAlias, zoneName);
                string newActionValue = actionValueStr.Replace(previousAlias, newEnemyName);
                actionValue.Value = FString.FromString(newActionValue, Encoding.UTF8);
            }

            // Add new effects to the table later to avoid modifying the array while looping through it (if an enemy summons an enemy which can summon another enemy)
            EffectsToAdd.Add(newEffect);

            // Handle summon effects for M_BotUpperBody which is triggered by a different effect through ChainEffectAliasArray
            if (chainSummonEffect)
            {
                ReplaceSummonEffect(assets, characters, spawnEvent, rndCategory, rndAlias, zoneName, (ArrayPropertyData)newEffect["ChainEffectAliasArray"]);
            }
        }
    }

    static void FindEffects(UAsset Effects)
    {
        Log("Parsing summon effects...");
        DataTableExport table = (DataTableExport)Effects.Exports[0];
        List<StructPropertyData> effects = table.Table.Data;

        int x = -1;
        foreach(StructPropertyData row in effects)
        {
            // Save the index of relevant summon effects for later so we don't have to loop through all effects countless times
            x++;
            string effectName = row.Name.Value.ToString();
            if(!effectName.Contains("Summon")) continue;
            if(RelevantSummonEffectIndices.ContainsKey(effectName)) RelevantSummonEffectIndices[effectName] = x;
        }
    }

    static void RandomizeBossSummons(AssetGroup assets, Random rndCategory, Random rndAlias)
    {
        Log("Replacing boss summons...");
        DataTableExport charactersTable = (DataTableExport)assets.Characters.Exports[0];
        List<StructPropertyData> characters = charactersTable.Table.Data;
        DataTableExport table = (DataTableExport)assets.Effects.Exports[0];
        List<StructPropertyData> effects = table.Table.Data;

        // Randomize Maelstrom and Marionette summons (consistent)
        foreach(StructPropertyData row in effects)
        {
            string effectName = row.Name.Value.ToString();
            if(!effectName.Contains("Summon")) continue;
            if(!effectName.Contains("Marionette_Summon") && !effectName.Contains("Maelstrom_Summon")) continue;
            if(effectName.Contains("ChainCheck") || effectName.Contains("SummonLoop")) continue;

            // Check which zone the boss is in to ensure proper summon stat scaling
            // Maelstrom zone is currently set manually since he is not being randomized
            string zoneName = "ATL";
            if(effectName.Contains("Projectile2") || effectName.Contains("AYL")) zoneName = "AYL";
            else if(effectName.Contains("Marionette") && BossLocations.ContainsKey("SE_M_Marionette_01")) zoneName = BossLocations["SE_M_Marionette_01"];
            zoneName = $"Summon_{zoneName}";

            StrPropertyData actionValue = (StrPropertyData)row["ActionValue1"];
            string actionValueStr = actionValue.Value.ToString();
            string previousAlias = Regex.Replace(actionValueStr.Split("{\"CharacterAlias\":\"")[1], "\".*", $"");
            string replacementAlias = PickRandomEnemy(previousAlias, "BOSS_SUMMON", EnemyRank.Animal, rndCategory, rndAlias);
            // Knowlingly pass the effect instead of a spawnEvent. Only the name is used in the function so it doesn't matter
            string newEnemyName = ModifyEnemy(assets, previousAlias, replacementAlias, characters, row, rndCategory, rndAlias, zoneName);
            actionValue.Value = FString.FromString(actionValueStr.Replace(previousAlias, newEnemyName), Encoding.UTF8);
        }
    }

    static void AddEffects(UAsset Effects)
    {
        Log("Adding effects...");
        DataTableExport table = (DataTableExport)Effects.Exports[0];
        List<StructPropertyData> effects = table.Table.Data;

        foreach(StructPropertyData effect in EffectsToAdd)
        {
            effects.Add(effect);
        }
    }

    static void ParseSoundEvents(SoundAssetGroup soundAssets)
    {
        DataTableExport table = (DataTableExport)soundAssets.SoundEvents.Exports[0];
        List<StructPropertyData> soundEvents = table.Table.Data;
        DataTableExport table2 = (DataTableExport)soundAssets.SoundEventLevelSequences.Exports[0];
        List<StructPropertyData> soundEventLevelSequences = table2.Table.Data;

        int x = -1;
        SoundEventIds = [];
        foreach (StructPropertyData soundEvent in soundEvents)
        {
            x++;
            string soundEventName = soundEvent.Name.Value.ToString();
            if(!SoundEventIds.ContainsKey(soundEventName)) SoundEventIds.Add(soundEventName, x);
        }

        int y = -1;
        SoundEventLevelSequenceIds = [];
        foreach (StructPropertyData soundEventLevelSequence in soundEventLevelSequences)
        {
            y++;
            string name = soundEventLevelSequence.Name.Value.ToString();
            if(!SoundEventLevelSequenceIds.ContainsKey(name)) SoundEventLevelSequenceIds.Add(name, y);
        }

        BGMShuffleList = [];
        foreach(KeyValuePair<string, BossBGM> kvp in BossBGMs)
        {
            BGMShuffleList.Add(kvp.Key);
        }
    }

    static void ModifySoundEvents(SoundAssetGroup soundAssets, string originalAlias, string replacementAlias, string spawnEventName)
    {
        DataTableExport table = (DataTableExport)soundAssets.SoundEvents.Exports[0];
        List<StructPropertyData> soundEvents = table.Table.Data;
        DataTableExport table2 = (DataTableExport)soundAssets.SoundEventLevelSequences.Exports[0];
        List<StructPropertyData> soundEventLevelSequences = table2.Table.Data;

        // Pick random replacementAlias in random music mode
        if(bossMusicMode == 2)
        {
            List<string> tempShuffleList = [];
            foreach(string s in BGMShuffleList)
            {
                // Try to make sure the replacement music has the same number of phases as the boss
                if(BossBGMs[replacementAlias].eventBattleStates[2] != "" && BossBGMs[s].eventBattleStates[2] == "") continue;
                if(BossBGMs[replacementAlias].eventBattleStates[2] == "" && BossBGMs[s].eventBattleStates[2] != "") continue;
                // Avoid replacing it with a duplicate of the same boss - unimplemented
                //if(enemyName.Contains(s)) continue;
                tempShuffleList.Add(s);
            }
            if(tempShuffleList.Count < 1) tempShuffleList = BGMShuffleList;
            replacementAlias = tempShuffleList[new Random().Next(0, tempShuffleList.Count)];
            BGMShuffleList.Remove(replacementAlias);
        }

        // Go through phase change (stance-based) sound events of the replacement bosses
        string phaseTargetAlias = bossMusicMode == 0 ? originalAlias : replacementAlias;
        foreach(KeyValuePair<string, int> ev in BossBGMs[replacementAlias].soundEvents)
        {
            if(ev.Key.Contains("Phase"))
            {
                // Create missing soundEvents for phase transitions
                bool cloned = false;
                StructPropertyData soundEvent;
                if (SoundEventIds.ContainsKey(ev.Key)) soundEvent = soundEvents[SoundEventIds[ev.Key]];
                else
                {
                    soundEvent = (StructPropertyData)soundEvents[SoundEventIds["M_HedgeBoarBrute_Phase2"]].Clone();
                    soundEvent.Name = FName.FromString(soundAssets.SoundEvents, ev.Key);
                    cloned = true;
                }

                // Only make changes if the boss has a phase 2 music
                if(BossBGMs[phaseTargetAlias].eventBattleStates[2] == "") continue;
                ((NamePropertyData)soundEvent["EventBattleState"]).Value = FName.FromString(soundAssets.SoundEvents, BossBGMs[phaseTargetAlias].eventBattleStates[2]);
                
                // Special case for Tachy - Phase 2 uses a different BGMTrack
                if(phaseTargetAlias == "UME_M_Tachy_01") ((StrPropertyData)soundEvent["MainBGMPath"]).Value = FString.FromString("/Game/Sound/SoundAsset/BGMTrack/BGMTrack_Matrix_XI/BGM_ME_ZONE_07.BGM_ME_ZONE_07", Encoding.UTF8);
                if(cloned) soundEvents.Add(soundEvent);
            }
        }

        // Add soundEvents for bosses missing intro cutscene soundEventLevelSequences (AreaCVol Enable events)
        // If not in arena-based music mode, also modify all remaining soundEvents for the arena accordingly
        foreach(KeyValuePair<string, int> ev in BossBGMs[originalAlias].soundEvents)
        {
            if(!ev.Key.Contains("Phase") && (bossMusicMode == 1 || ev.Key.Contains("_Enable")))
            {
                // Create extra soundEvents for bosses missing their intro cutscene soundEventLevelSequences
                bool cloned = false;
                StructPropertyData soundEvent;
                if (SoundEventIds.ContainsKey(ev.Key)) soundEvent = soundEvents[SoundEventIds[ev.Key]];
                else
                {
                    soundEvent = (StructPropertyData)soundEvents[SoundEventIds["M_HedgeBoarBrute_Phase2"]].Clone();
                    soundEvent.Name = FName.FromString(soundAssets.SoundEvents, ev.Key);
                    cloned = true;
                }

                string eventBattleState = BossBGMs[replacementAlias].eventBattleStates[ev.Value];
                if(eventBattleState == "") eventBattleState = BossBGMs[replacementAlias].eventBattleStates[1];
                ((NamePropertyData)soundEvent["EventBattleState"]).Value = FName.FromString(soundAssets.SoundEvents, eventBattleState);
                ((StrPropertyData)soundEvent["MainBGMPath"]).Value = FString.FromString(BossBGMs[replacementAlias].BGMPath, Encoding.UTF8);
                if(cloned) soundEvents.Add(soundEvent);
            }
        }

        // Stop here if in arena-based music mode
        if(bossMusicMode == 1) return;

        // Go through soundEventLevelSequences which are cutscene triggers for soundEvents
        foreach(KeyValuePair<string, List<int>> ev in BossBGMs[originalAlias].levelSequenceTriggers)
        {
            // Change soundEventLevelSequences to reference the correct soundEvents
            StructPropertyData sequence = soundEventLevelSequences[SoundEventLevelSequenceIds[ev.Key]];
            List<string> sequenceSoundEvents = ["", ""];
            foreach(KeyValuePair<string, int> sev in BossBGMs[originalAlias].soundEvents)
            {
                if(sev.Key.Contains("Phase")) continue;
                if(sev.Value == ev.Value[0] && sequenceSoundEvents[0] == "") sequenceSoundEvents[0] = sev.Key;
                if(sev.Value == ev.Value[1] && sequenceSoundEvents[1] == "") sequenceSoundEvents[1] = sev.Key;
            }

            // Add new soundEvents in case the original boss was using generic eventBattleStates (INTRO, BOSS, P2)
            for(int x = 0; x < 2; x++)
            {
                if(ev.Value[x] != -1 && sequenceSoundEvents[x] == "")
                {
                    sequenceSoundEvents[x] = $"Custom_{x}_{originalAlias}";
                    StructPropertyData soundEvent = (StructPropertyData)soundEvents[SoundEventIds["M_HedgeBoarBrute_Phase2"]].Clone();
                    soundEvent.Name = FName.FromString(soundAssets.SoundEvents, sequenceSoundEvents[x]);

                    string eventBattleState = BossBGMs[replacementAlias].eventBattleStates[ev.Value[x]];
                    if(eventBattleState == "") eventBattleState = BossBGMs[replacementAlias].eventBattleStates[1];
                    ((NamePropertyData)soundEvent["EventBattleState"]).Value = FName.FromString(soundAssets.SoundEvents, eventBattleState);
                    ((StrPropertyData)soundEvent["MainBGMPath"]).Value = FString.FromString(BossBGMs[replacementAlias].BGMPath, Encoding.UTF8);
                    soundEvents.Add(soundEvent);
                }
            }

            ((NamePropertyData)sequence["LevelSequenceBeginSoundEvent"]).Value = ev.Value[0] == -1 ? null : FName.FromString(soundAssets.SoundEventLevelSequences, sequenceSoundEvents[0]);
            ((NamePropertyData)sequence["LevelSequenceFinishSoundEvent"]).Value = ev.Value[1] == -1 ? null : FName.FromString(soundAssets.SoundEventLevelSequences, sequenceSoundEvents[1]);
        }
    }

    static void ModifySkillActiveSteps(UAsset asset)
    {
        Log("Modifying skillActiveSteps...");
        DataTableExport skillActiveStepsTable = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> skillActiveSteps = skillActiveStepsTable.Table.Data;
        
        foreach(StructPropertyData row in skillActiveSteps)
        {
            ArrayPropertyData selfMoves = (ArrayPropertyData)row["SelfMoveAliasArray"];
            ArrayPropertyData targetMoves = (ArrayPropertyData)row["TargetMoveAliasArray"];

            // Remove RavenBeast world coordinate teleportation steps
            if(row.Name.Value.ToString().Contains("M_RavenBeast_"))
            {
                // Old solution which caused some AI bugs - No longer necessary after altering the characterMove values
                /*selfMoves.Value = selfMoves.Value.Where(val =>
                    !val.ToString().Contains("M_RavenBeast_PhaseChange3_Move2") &&
                    !val.ToString().Contains("M_RavenBeast_ColonyDashSky_Move1") &&
                    !val.ToString().Contains("M_RavenBeast_ColonyDashSky_Move3") &&
                    !val.ToString().Contains("M_RavenBeast_ColonyDashSky_Move5") &&
                    !val.ToString().Contains("M_RavenBeast_ColonyDashSky_Move7") &&
                    !val.ToString().Contains("M_RavenBeast_FlyRoutine1_Move2")
                ).ToArray();*/

                targetMoves.Value = targetMoves.Value.Where(val => !val.ToString().Contains("M_RavenBeast_PhaseChange3_Move4")).ToArray();
            }
        }
    }

    static void ModifyCharacterMoves(UAsset asset)
    {
        Log("Modifying characterMoves...");
        DataTableExport characterMoveTable = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> characterMoves = characterMoveTable.Table.Data;
        
        foreach(StructPropertyData row in characterMoves)
        {
            string moveName = row.Name.Value.ToString();

            // Replace M_RavenBeast world position movement with nothing-movement to prevent out of bounds teleportation
            if("M_RavenBeast_PhaseChange3_Move2, M_RavenBeast_PhaseChange3_Move4, M_RavenBeast_ColonyDashSky_Move1, M_RavenBeast_ColonyDashSky_Move3, M_RavenBeast_ColonyDashSky_Move5, M_RavenBeast_ColonyDashSky_Move7, M_RavenBeast_FlyRoutine1_Move2".Contains(moveName))
            {
                ((EnumPropertyData)row["MoveType"]).Value = FName.FromString(asset, "MoveTransformType_Static");
                ((EnumPropertyData)row["PositionType"]).Value = FName.FromString(asset, "MovePositionType_Self");
                ((EnumPropertyData)row["PositionDirectionAxis"]).Value = FName.FromString(asset, "MoveDirectionAxis_Self");
                ((BoolPropertyData)row["bCheckRuleMoveBlockArea"]).Value = true;
                ((FloatPropertyData)row["ForwardValue"]).Value = 0.0F;
                ((FloatPropertyData)row["RightValue"]).Value = 0.0F;

                // Different up values for each move
                if("M_RavenBeast_ColonyDashSky_Move7".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = -612.0F;
                else if("M_RavenBeast_PhaseChange3_Move2".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = 400.0F;
                else if("M_RavenBeast_PhaseChange3_Move4".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = 145.0F;
                else if("M_RavenBeast_FlyRoutine1_Move2".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = 579.0F;
                else if("M_RavenBeast_ColonyDashSky_Move1".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = 1091.0F;
                else ((FloatPropertyData)row["UpValue"]).Value = 0.0F;
            }

            // Replace M_Crawler map center warp with relative backwards warp
            if(moveName == "M_Crawler_WarpMapCenter_Move1")
            {
                ((EnumPropertyData)row["MoveType"]).Value = FName.FromString(asset, "MoveTransformType_Static");
                ((EnumPropertyData)row["PositionType"]).Value = FName.FromString(asset, "MovePositionType_Target");
                ((FloatPropertyData)row["ForwardValue"]).Value = -2500.0F;
                ((FloatPropertyData)row["RightValue"]).Value = 0.0F;
                ((FloatPropertyData)row["UpValue"]).Value = 0.0F;
            }

            // Replace Elder Phase 2 world position movement with relative movement to prevent out of bounds teleportation
            if("M_ElderPhase2_KillRoutine_Move1, M_ElderPhase2_KillRoutine2_Move1, M_ElderPhase2_BlinkCenterShot_Move2, M_ElderPhase2_PhaseChange3_Move2, M_ElderPhase2_PhaseChange3_Move5".Contains(moveName))
            {
                ((EnumPropertyData)row["MoveType"]).Value = FName.FromString(asset, "MoveTransformType_Static");
                ((EnumPropertyData)row["PositionType"]).Value = FName.FromString(asset, "MovePositionType_Self");
                ((EnumPropertyData)row["PositionDirectionAxis"]).Value = FName.FromString(asset, "MoveDirectionAxis_Self");
                //((EnumPropertyData)row["RotationType"]).Value = FName.FromString(asset, "MoveRotationType_Target");
                ((BoolPropertyData)row["bCheckRuleMoveBlockArea"]).Value = true;
                ((FloatPropertyData)row["ForwardValue"]).Value = 0.0F;
                ((FloatPropertyData)row["RightValue"]).Value = 0.0F;

                // Different upwards values for each move
                if("M_ElderPhase2_KillRoutine2_Move1, M_ElderPhase2_BlinkCenterShot_Move2, M_ElderPhase2_PhaseChange3_Move5".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = 400.0F;
                else if("M_ElderPhase2_PhaseChange3_Move2".Contains(moveName)) ((FloatPropertyData)row["UpValue"]).Value = 487.0F;
                else ((FloatPropertyData)row["UpValue"]).Value = 861.0F;
            }
        }
    }

    static void ModifyZoneTriggers(UAsset asset)
    {
        Log("Modifying zoneTriggers...");
        DataTableExport table = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> zoneTriggers = table.Table.Data;

        foreach(StructPropertyData row in zoneTriggers)
        {
            // Prevent Belial 2 entry cutscene from triggering since it somehow breaks the replacement's animations
            if(row.Name.Value.ToString() == "SE_06_ZTrigger_005")
            {
                ArrayPropertyData touchEvents = (ArrayPropertyData)row["TouchEvents"];
                touchEvents.Value = [];
                touchEvents.IsZero = true;
            }

            // Prevent SkullJuggernaut cutscene from triggering since it sets the replacement's scale to 1.3
            if(row.Name.Value.ToString() == "ME_05_ZTrigger_009")
            {
                ArrayPropertyData touchEvents = (ArrayPropertyData)row["TouchEvents"];
                touchEvents.Value = [];
                touchEvents.IsZero = true;
            }
        }
    }

    static void ModifyZoneEvents(UAsset asset)
    {
        Log("Modifying zoneEvents...");
        DataTableExport table = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> zoneEvents = table.Table.Data;
        List<StructPropertyData> newEvents = [];
        
        foreach(StructPropertyData row in zoneEvents)
        {
            string eventName = row.Name.Value.ToString();

            // Replace Mann phase 2 cutscene with the next event in the chain to prevent being teleported out of bounds
            if(eventName == "Xion_Boss_Mann_E_ActorEff_006")
            {
                ArrayPropertyData finishEventsArray = (ArrayPropertyData)row["FinishEvents"];
                finishEventsArray.Value = finishEventsArray.Value.Append(new NamePropertyData { Value = FName.FromString(asset, "Xion_Boss_Mann_E_ActorEff_008")}).ToArray();

                ArrayPropertyData addEventsArray = (ArrayPropertyData)row["AddEvents"];
                addEventsArray.Value[0].IsZero = true;
                addEventsArray.Value = addEventsArray.Value.Where(val => !val.ToString().Contains("Xion_Boss_Mann_E_Theater_002")).ToArray();
            }

            // Clone a theater trigger event and modify it for the Tachy arena
            if(eventName == "Xion_Boss_Mann_E_Theater_003")
            {
                // A way to trigger the Tachy death theater event because it's normally tied to a finisher move that doesn't work with replacement bosses
                StructPropertyData newEvent = (StructPropertyData)row.Clone();
                newEvent.Name = FName.FromString(asset, "CUSTOM_Tachy_Die");
                ((NamePropertyData)newEvent["EventAlias"]).Value = FName.FromString(asset, "CUSTOM_Tachy_Die_Theater");
                ((UInt32PropertyData)newEvent["ID"]).Value = 9001;
                newEvents.Add(newEvent);
            }
        }
        foreach(StructPropertyData ev in newEvents){ zoneEvents.Add(ev); }
    }

    static void ModifyEventTheaters(UAsset asset)
    {
        Log("Modifying eventTheaters...");
        DataTableExport table = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> eventTheaters = table.Table.Data;
        List<StructPropertyData> newTheaters = [];

        // Find and clone a regular theater event to modify
        foreach(StructPropertyData row in eventTheaters)
        {
            string theaterName = row.Name.Value.ToString();

            if(theaterName == "Xion_Boss_Mann_E_Theater_003")
            {
                // Create Tachy death theater event because it's normally tied to a finisher move that doesn't work with replacement bosses
                StructPropertyData newTheater = (StructPropertyData)row.Clone();
                newTheater.Name.Value = FString.FromString("CUSTOM_Tachy_Die_Theater", Encoding.UTF8);
                ((NamePropertyData)newTheater["TheaterAlias"]).Value = FName.FromString(asset, "CUSTOM_Tachy_Die_Theater");
                ((StrPropertyData)newTheater["TheaterAssetPath"]).Value = FString.FromString("/Game/GameDesign/Level/Theater/Matrix/MatrixXI/ME06/Theaters/MV_ME06_Tachy_Die_Theater.MV_ME06_Tachy_Die_Theater", Encoding.UTF8);
                newTheaters.Add(newTheater);
            }

            if(theaterName == "Nest_10_E_Theater_003")
            {
                // Replace Adam encounter cutscene with Adam battle "retry" so the player can't choose the other boss
                ((NamePropertyData)row["TheaterAlias"]).Value = FName.FromString(asset, "MV_Nest_Retry_Elder_Battle");
                ((StrPropertyData)row["TheaterAssetPath"]).Value = FString.FromString(
                    "/Game/GameDesign/Level/Theater/Nest/Nest20/Theater/MV_Nest_Retry_Elder_Battle.MV_Nest_Retry_Elder_Battle",
                    Encoding.UTF8
                );
            }
        }
        foreach(StructPropertyData s in newTheaters){ eventTheaters.Add(s); }
    }

    static void ModifyAI(UAsset aiAsset)
    {
        Log("Modifying TachyAI...");
        List<Export> exports = aiAsset.Exports;

        foreach(NormalExport exp in exports)
        {
            ArrayPropertyData skillName = (ArrayPropertyData)exp["SkillName"];
            if(skillName == null) continue;
            foreach(StrPropertyData skill in skillName.Value)
            {
                // Replace Tachy skills M_Tachy_BlinkStageMiddle1 and M_Tachy_BlinkStageMiddle2 to jump backwards instead of teleporting out of bounds
                if(skill.Value.ToString().Contains("M_Tachy_BlinkStageMiddle")) skill.Value = FString.FromString("M_Tachy_MoveBackFar", Encoding.UTF8);
            }
        }
    }

    static void ModifyVanillaCharacters(UAsset asset)
    {
        DataTableExport charactersTable = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> characters = charactersTable.Table.Data;

        foreach(StructPropertyData row in characters)
        {
            string charName = row.Name.Value.ToString();

            // Increase fishing power
            if(charName.Contains("Player"))
            {
                ((FloatPropertyData)row["FishingAttackPower"]).Value *= fishingPowerMultiplier;
            }
            // Lower Hive HP
            else if(charName.Contains("RoadBlock"))
            {
                ((IntPropertyData)row["MaxHP"]).Value = (int)Math.Round(((IntPropertyData)row["MaxHP"]).Value * enemyHPMultiplier * hiveHPMultiplier, 0);
            }
        }
    }

    static void ShuffleNPCAppearances(UAsset asset)
    {
        Log("Shuffling NPC appearances...");
        DataTableExport dtExport = (DataTableExport)asset.Exports[0];
        List<StructPropertyData> entries = dtExport.Table.Data;
        Random rndAppearance = new();

        foreach(StructPropertyData row in entries){
            NamePropertyData refAppearance = (NamePropertyData)row["RefAppearance"];
            string apr = refAppearance.Value.ToString();
            // Avoid replacing some stuff as they cause crashes or other issues
            if(refAppearance.Value != null && apr.StartsWith("N_") && !apr.Contains("Dummy") && !apr.Contains("Camera") && !apr.Contains("Roxa") && !apr.Contains("Tachy") && !apr.Contains("Drone") && !apr.Contains("Raven") && !apr.Contains("Adam") && !apr.Contains("Lily")) {
                string replacementAppearance = EnemyAppearances[rndAppearance.Next(EnemyAppearances.Count)];
                refAppearance.Value = FName.FromString(asset, replacementAppearance);
                //NamePropertyData defaultStanceAlias = (NamePropertyData)row["DefaultStanceAlias"];
                //defaultStanceAlias.Value = FName.FromString(asset, replacementAppearance + "_Default");
                //if(debugLogging) Log($"{row.Name.Value}: {refAppearance.Value} => {replacementAppearance}");
            };
        }
    }

    static void RemoveFromDict(Dictionary<string, string[]> dict, string key, string name)
    {
        List<string> tempList = dict[key].ToList();
        if(name != "")
        {
            tempList.Remove(name);
            dict[key] = tempList.ToArray();
            if(dict[key].Length < 1) dict.Remove(key);
        }else
        {
            dict.Remove(key);
        }

    }

    async static Task RunRetoc(string arguments)
    {
        var psi = new ProcessStartInfo
        {
            FileName = retocPath,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        };
        using var process = Process.Start(psi)!;
        string output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();
    }

    async static Task RetocToLegacy(string uAssetName)
    {
        if(File.Exists($"{unpackTablePath}/{uAssetName}") || File.Exists($"{unpackAIPath}/{uAssetName}"))
        {
            return;
        }
        await RunRetoc($"to-legacy \"{gamePakPath}\" \"{tempPath}/unpacked\" -f \"{uAssetName}\"");
    }

    async static Task RetocToZen()
    {
        string modName = "SBEnemyRandomizer_P";
        await RunRetoc($"to-zen \"{tempPath}/modified\" \"{tempPath}/{modName}.utoc\" --version UE4_26");

        Directory.CreateDirectory(gamePakPath + "/~mods");
        File.Move($"{tempPath}/{modName}.pak", gamePakPath + $"/~mods/{modName}.pak", overwrite: true);
        File.Move($"{tempPath}/{modName}.ucas", gamePakPath + $"/~mods/{modName}.ucas", overwrite: true);
        File.Move($"{tempPath}/{modName}.utoc", gamePakPath + $"/~mods/{modName}.utoc", overwrite: true);
        Log("Finished! Mod moved to game directory!");
    }

    static UAsset ReadUAsset(string uAssetPath, Usmap mappings){
        return new UAsset(uAssetPath, EngineVersion.VER_UE4_26, mappings);
    }

    static void SaveUAsset(UAsset asset, string path)
    {
        asset.Write(path);
    }

}