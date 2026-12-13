namespace SBEnemyRandomizer.src;

using System.IO;
using static SBEnemyRandomizer.src.GameData;

public class GlobalSettings
{
    #if DEBUG
    public static string gamePath = "D:/Steam/steamapps/common/StellarBlade";   // Game folder path for cli testing
    public static bool debugLogging = true;
    #else
    public static string gamePath = "";
    public static bool debugLogging = false;
    #endif
    public static string version = "SBEnemyRandomizer v1.0.0";
    // General settings
    public static int seed = 0;
    public static bool shuffleNPCAppearances = false;
    public static bool resetAllEnemySpawnsOnLoad = false;
    public static float enemyHPMultiplier = 1.0F;
    public static float enemyAttackMultiplier = 1.0F;
    public static int bossMusicMode = 0;
    // Testing settings
    public static string forceReplacementBossName = "";
    public static string forceReplacementEnemyName = "";
    public static string forceReplacementForEvent = "";
    public static bool blockAIForTesting = false;
    public static string customZoneNameRestriction = "";
    public static EnemyRank? customRankRestriction = null;
    public static bool keepVanilla = false;
    public static bool logToFileForDebug = false;
    // Unrelated QoL settings
    public static float fishingPowerMultiplier = 1.0F;
    public static float hiveHPMultiplier = 1.0F;

    // Which rank of enemy should an enemy of a given rank be changed to? (currently unimplemented)
    public static bool smallToSmall = true;
    public static bool smallToNormal = false;
    public static bool smallToBoss = false;
    public static bool normalToSmall = false;
    public static bool normalToNormal = true;
    public static bool normalToBoss = false;
    public static bool bossToSmall = false;
    public static bool bossToNormal = false;
    public static bool bossToBoss = true;
    // Extra boss settings
    public static bool shuffleBosses = true;
    public static bool preventGunBossesBeforeXion = true;
    public static bool tryPlaceDuplicatesForAvoidableFights = true;
    public static bool includeMann = true;
    public static bool includeScarlet = true;
    public static bool dlcPresent = true;
    // IDs for new table rows
    public static uint incrementalID = 989999999;
    public static uint incrementalEffectID = 89999999;
    public static uint incrementalEventActorEffectID = 10000;

    // Use project folder as base directory for debugging
    #if DEBUG
    public static readonly string basePath = Directory.GetCurrentDirectory();
    #else
    public static readonly string basePath = AppContext.BaseDirectory;
    #endif
    // Relative paths and subfolders
    public static string gamePakPath = "";
    public static readonly string tableSubdirectory = "SB/Content/Local/Data";
    public static readonly string aiSubdirectory = "SB/Content/GameDesign/Combat/BehaviorTree/Monster";
    public static readonly string tempPath = Path.Combine(basePath, "temp");
    public static readonly string retocPath = Path.Combine(basePath, "tools/retoc/retoc.exe");
    public static readonly string mapPath = Path.Combine(basePath, "tools/StellarBlade_1.5.0.usmap");
    public static readonly string logPath = Path.Combine(basePath, "logs");
    // Temp folders. The subdirectories of the modified assets must match how they were extracted
    public static readonly string unpackTablePath = $"{tempPath}/unpacked/{tableSubdirectory}";
    public static readonly string unpackAIPath = $"{tempPath}/unpacked/{aiSubdirectory}";
    public static readonly string repackTablePath = $"{tempPath}/modified/{tableSubdirectory}";
    public static readonly string repackAIPath = $"{tempPath}/modified/{aiSubdirectory}";
    // List of assets to unpack / repack
    public static readonly List<string> assetNames = [
        "CharacterTable",
        "EventSpawnTable",
        "EventNewGamePlusSpawnTable",
        "LevelTargetFilter",
        "EventActorEffectTable",
        "ConditionTable",
        "EffectTable",
        "CharacterMoveTable",
        "SkillActiveStepTable",
        "ZoneEventTable",
        "ZoneTriggerTable",
        "EventTheaterTable",
        "M_Tachy_AI",
        "SoundEventTable",
        "AchievementTable",
        "SoundEventLevelSequenceTable",
    ];
}