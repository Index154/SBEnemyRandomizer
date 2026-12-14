using UAssetAPI.PropertyTypes.Structs;

namespace SBEnemyRandomizer.src;

public static class GameData
{
    // Zones:
    /* 
    SD = Star Descent / Beach
    DED = Drowned Eidos District / Eidos 7
    DED40 / DEDA = Eidos 9
    DEDN = "Drowned Eidos District Night" (idk)
    WLA = Wasteland A
    WLAN = Wasteland A Night (idk)
    ATL = Altess Levoire
    ME / UME = Matrix Eleven
    FA = Forbidden Area (not the one in Wasteland, seems unused)
    DLC02 = "DLCMatrix13" (idk)
    WLB = Wasteland B / Great Desert
    AYL = Abyss Levoire
    SE = Space Elevator / Spire 4
    NST = Nest
    SYJ = Seems to be related to the Nikke DLC based on the enemy spawns
    LYC = Idk, unused

    The challenge mode bosses all have their own zones. These are all named like "Zone_<Zonecode>_Boss_<Bossname>"
    There are a lot of other zones but I'm pretty sure they don't have any enemy spawns in them or they're simply inaccessible
    */
    public static readonly List<string> RelevantZones = [
        "Zone_SD_10",
        "Zone_DED10",
        "Zone_DED20",
        "Zone_DED30",
        "Zone_DED50",
        "Zone_WLA_10",
        "Zone_WLA_20",
        "Zone_WLA_30",
        "Zone_WLA_40",
        "Zone_WLA_50",
        "Zone_WLA_60",
        "Zone_WLA_61",
        //"Zone_WLAN_10",
        "Zone_ATL_01",
        "Zone_ATL_02",
        "Zone_ATL_03",
        "Zone_ME_01",
        "Zone_ME_02",
        "Zone_ME_03",
        "Zone_ME_04",
        "Zone_ME_05",
        "Zone_ME_06",
        //"Zone_FA_01",
        //"Zone_FA_02",
        //"Zone_FA_03",
        //"Zone_DLC02_10",
        //"Zone_DLC02_20",
        //"Zone_DLC02_30",
        //"Zone_DLC02_40",
        "Zone_WLB_10",
        "Zone_WLB_20",
        "Zone_WLB_30",
        "Zone_WLB_40",
        "Zone_WLB_50",
        "Zone_WLB_60",
        "Zone_AYL_01",
        "Zone_AYL_02",
        "Zone_AYL_03",
        "Zone_AYL_04",
        "Zone_AYL_05",
        "Zone_AYL_06",
        "Zone_DED40",
        //"Zone_DEDN_10",   // Ignoring it for now, figure out if it matters by testing!
        "Zone_SE_01",
        "Zone_SE_02",
        "Zone_SE_03",
        "Zone_SE_04",
        "Zone_SE_05",
        "Zone_SE_06",
        "Zone_SE_07",
        "Zone_SE_08",
        "Zone_SE_09",
        "Zone_SE_10",
        "Zone_Nest_10",
        "Zone_Nest_20",
        "Zone_Nest_30",
        "Zone_Nest_40",
        //"Zone_SYJ_01",
        //"Zone_SYJ_02",
        //"Zone_SYJ_P",
        //"Zone_LYC02GO",
        "Zone_Xion_21"
    ];
    
    public enum EnemyRank{
        Animal,
        Normal,
        Elite,
        Boss
    };

    public static readonly List<string> EnemyAppearances = [
        "M_GorillaB",
        "M_GorillaBrokenHead",
        "M_Tachy",
        "M_Crawler",
        "M_RavenBeast",
        "M_Raven",
        "M_ExoSuit",
        "M_ElderPhase1",
        "M_ElderPhase2",
        "M_GrubShooterElite",
        "M_Sawshark",
        "M_SawsharkWasteland",
        "M_SkullJuggernaut",
        "M_Marionette",
        "M_WeaponMaster",
        "M_Maelstrom",
        "M_Opener",
        "M_OpenerWasteland",
        "M_HedgeBoarBrute",
        "M_Behemoth",
        "M_RoyalGuardFemale",
        "M_Mann",
        "M_Scarlet",
        "M_ClriketA",
        "M_ClriketB",
        "M_GrubDash",
        "M_GrubDashB",
        "M_BarnacleA",
        "M_Hydra",
        "M_HydraB",
        "M_HydraC",
        "M_AntlionC",
        "M_AntlionD",
        "M_MiteD",
        "M_SkullHammer",
        "M_SkullSword",
        "M_SkullSpear",
        "M_SkullGunner",
        "M_BotAnimal",
        "M_BotRange",
        "M_TurretLaser",
        "M_TurretLaserB",
        "M_TurretLaserC",
        "M_TentacleB",
        "M_BotAttacker",
        "M_BotDefense",
        "M_BotCommon",
        "M_Lump",
        "M_LumpWhite",
        "M_LumpB",
        "M_SunFlower",
        "M_SunFlowerB",
        "M_LabMutant",
        "M_HunchbackA",
        "M_HunchbackB",
        "M_StatueA",
        "M_StatueB",
        "M_StatueC",
        "M_HedgeBoarA",
        "M_HedgeBoarB",
        "M_LurkerA",
        "M_LurkerB",
        "M_LesserBehemoth",
        "M_DroidTurret",
        "M_DroidOld",
        "M_Beholder",
        "M_Cocoon",
        "M_VipGuard",
        "M_StatueD",
        "M_Antlion",
        "M_AntlionB",
        "M_AntlionWhite",
        "M_AntlionE",
        "M_AntlionF",
        "M_MiteA",
        "M_MiteB",
        "M_MiteC",
        "M_Skulling",
        "M_DollHead",
        "M_Tentacle",
        "M_TentacleWhite",
        "M_BotUpperBody",
        "M_BotSupporter",
        "M_BodyBag",
        "M_LesserLurker",
        "M_ThornHead"
    ];

    public static readonly List<string> EnemyCategories = [
        "Antlion_0",
        "AntlionB",
        "AntlionC",
        "AntlionD",
        "AntlionE",
        "AntlionF",
        "AntlionWhite",
        "Antlion_Rolling",
        "Barnacle",
        "_Behemoth",
        "Beholder",
        "BodyBag",
        "BotAnimal",
        "BotAttacker",
        "BotCommon",
        "BotDefense",
        "BotRange",
        "BotSupporter",
        "BotUpperBody",
        "ClriketA",
        "ClriketB",
        "ClriketC",
        "Cocoon",
        "Crawler",
        "DollHead",
        "DroidOld",
        "DroidTurret",
        "ElderPhase1",
        "ElderPhase2",
        "ExoSuit",
        "Gorilla",
        "GrubDash",
        "GrubDashB",
        "GrubShooterElite",
        "GrubShooterEliteB",
        "HedgeBoarA",
        "HedgeBoarB",
        "HedgeBoarBrute",
        "HunchbackA",
        "HunchbackB",
        "Hydra",
        "HydraB",
        "HydraC",
        "LabMutant",
        "LesserBehemoth",
        "LesserLurker",
        "Lump",
        "LumpB",
        "LumpWhite",
        "LurkerA",
        "LurkerB",
        "Maelstrom",
        "Mann",
        "Marionette",
        "MiteA",
        "MiteB",
        "MiteC",
        "MiteD",
        "Opener",
        "Raven_",
        "RavenBeast",
        "RoyalGuardFemale",
        "Sawshark",
        "Scarlet",
        "SkullGunner",
        "SkullHammer",
        "SkullSpear",
        "SkullSword",
        "Skulling",
        "StatueA",
        "StatueB",
        "StatueC",
        "StatueD",
        "SunFlower",
        "SunFlowerB",
        "Tachy",
        "Tentacle",
        "TentacleB",
        "TentacleBGround",
        "TentacleGround",
        "TentacleWhite",
        "TentacleWhiteGround",
        "ThornHead",
        "TurretLaser",
        "TurretLaserB",
        "TurretLaserC",
        "VipGuard",
        "WeaponMasterA",
        "WeaponMasterB"
    ];

    public static readonly Dictionary<EnemyRank, string[]> EnemiesToReplace = new(){

        // Notes:
        // M_<Enemyname> seems to be the base form / template variant of an enemy. These are NOT actually spawned in any of the playable areas
            // The enemies that are actually spawned in the game are variants of the base forms with longer names including the codename for the area they are supposed to spawn in. These variants often have different stats when compared to each other
        // Some enemy variants have _Seq in the name. These do spawn in game but they appear to only be used for cutscenes. Examples: UME_M_SkullGunner_01_Seq, SD_M_RavenBeast_01_Seq
            // It's probably best to not randomize these for now since they shouldn't influence the actual battle encounters (unconfirmed)
        // The game differentiates between "Elite" and "Boss" but we might want to just put them all into the same category for the purpose of randomizing
        // The "Normal" enemy rank is actually split into "Normal1", "Normal2" and "Normal3" but I don't think this matters

        {EnemyRank.Boss, new[]{
            //"ATL_M_Maelstrom_01",     // Replacement bosses are not feasible to beat with limited ammo
            //"AYL_M_Maelstrom_01",
            "DEDA_M_GrubShooterElite_01",       
            "DED_M_GorillaB_01",
            "DED_M_GrubShooterElite_01",
            "DED_M_Opener_01",
            "NST_M_ElderPhase1_01",
            "NST_M_ElderPhase2_01",
            //"NST_M_ExoSuit_01",       // Replacement disabled because it lacks animations on first encounter
            "NST_M_Raven_01",
            "SD_M_HedgeBoarBrute_01",
            "SE_M_Crawler_01",
            "SE_M_Marionette_01",
            "SE_M_WeaponMasterA_01",
            "SE_M_WeaponMasterB_01",
            "UME_M_Sawshark_01",
            "UME_M_SkullJuggernaut_01",
            "UME_M_Tachy_01",
            //"WLAN_M_SkullJuggernaut_01",      // This variant has 7 spawns so we exclude it. Not sure if WLAN is a playable zone
            "WLA_M_GorillaBBrokenHead_01",
            "WLA_M_GrubShooterEliteB_01",
            "WLA_M_HedgeBoarBrute_01",
            "WLA_M_RoyalGuardFemale_01",
            "WLB_M_Behemoth_01",
            "WLB_M_OpenerWasteland_01",
            "WLB_M_RoyalGuardFemale_01",
            "WLB_M_SawsharkWasteland_01",
            "XION_M_RavenBeast_01"
        }},

        {EnemyRank.Normal, new[]{
            "DED_M_AntlionC_01",
            "DEDN_M_AntlionC_01",
            "WLA_M_AntlionC_01",
            "DED_M_AntlionC_02",
            "WLA_M_AntlionC_02",
            "WLB_M_AntlionD_01",
            "WLB_M_AntlionD_02",
            "AYL_M_BarnacleA_01",
            "DED_M_BarnacleA_01",
            "DEDA_M_BarnacleA_01",
            "UME_M_BarnacleA_01",
            "WLAN_M_BarnacleA_01",
            "AYL_M_BarnacleA_02",
            "DEDA_M_BarnacleA_02",
            "DEDA_M_BarnacleA_03",
            "SD_M_Beholder_01",
            "WLA_M_Beholder_01",
            "SD_M_Beholder_02",
            "SE_M_BotAnimal_01",
            "SE_M_BotAnimal_02",
            "SE_M_BotAnimal_03",
            "SE_M_BotAttacker_01",
            "SE_M_BotAttacker_02",
            "SE_M_BotAttacker_03",
            "SE_M_BotCommon_01",
            "SE_M_BotCommon_02",
            "SE_M_BotCommon_03",
            "SE_M_BotDefense_01",
            "SE_M_BotDefense_02",
            "SE_M_BotDefense_03",
            "SE_M_BotDefense_04",
            "SE_M_BotRange_01",
            "DED_M_ClriketA_01",
            "DED_M_ClriketADash_01",
            "DEDA_M_ClriketADash_01",
            "UME_M_ClriketADash_01",
            "DED_M_ClriketAGround_01",
            "DED_M_ClriketB_01",
            "DEDA_M_ClriketB_01",
            "DED_M_ClriketB_02",
            "DEDA_M_ClriketB_02",
            "DED_M_ClriketB_03",
            "DEDA_M_ClriketB_03",
            "DED_M_ClriketB_04",
            "DED_M_ClriketBBlitz_01",
            "DEDA_M_ClriketBBlitz_01",
            "DEDN_M_ClriketBBlitz_01",
            "DED_M_ClriketBChain_01",
            "DEDA_M_ClriketBChain_01",
            "DEDN_M_ClriketBChain_01",
            "UME_M_ClriketBChain_01",
            "DED_M_ClriketBGround_01",
            "DEDA_M_ClriketBGround_01",
            "DED_M_ClriketBTutorial_01",
            "DED_M_ClriketCFear_01",
            "DEDA_M_ClriketCFear_01",
            "DEDN_M_ClriketCFear_01",
            "UME_M_ClriketCFear_01",
            "DED_M_ClriketCGrab_01",
            "DEDA_M_ClriketCGrab_01",
            "DEDN_M_ClriketCGrab_01",
            "UME_M_ClriketCGrab_01",
            "DEDA_M_Cocoon_01",
            "WLA_M_DroidOld_01",
            "WLB_M_DroidOld_01",
            "WLA_M_DroidTurret_01",
            "WLB_M_DroidTurret_01",
            "WLA_M_DroidTurret_02",
            "WLA_M_DroidTurretStanbyToNormal_01",
            "WLB_M_DroidTurretStanbyToNormal_01",
            "DED_M_GrubDash_01",
            "DEDA_M_GrubDash_01",
            "DEDA_M_GrubDash_02",
            "WLA_M_GrubDashB_01",
            "DEDA_M_GrubDashWithBoss_01",
            "WLA_M_HedgeBoarA_01",
            "WLAN_M_HedgeBoarA_01",
            "WLA_M_HedgeBoarB_01",
            "WLAN_M_HedgeBoarB_01",
            "ATL_M_HunchbackA_01",
            "AYL_M_HunchbackA_01",
            "WLA_M_HunchbackA_01",
            "WLAN_M_HunchbackA_01",
            "WLB_M_HunchbackA_01",
            "ATL_M_HunchbackASitting_01",
            "AYL_M_HunchbackASitting_01",
            "ATL_M_HunchbackB_01",
            "AYL_M_HunchbackB_01",
            "WLA_M_HunchbackB_01",
            "WLAN_M_HunchbackB_01",
            "WLB_M_HunchbackB_01",
            "AYL_M_HunchbackB_02",
            "AYL_M_HunchbackBRangeOnly_01",
            "ATL_M_HunchbackBSitting_01",
            "AYL_M_HunchbackBSitting_01",
            "DED_M_Hydra_01",
            "DEDA_M_Hydra_01",
            "DEDA_M_Hydra_02",
            "DED_M_HydraB_01",
            "DEDA_M_HydraB_01",
            "DEDN_M_HydraB_01",
            "DEDA_M_HydraB_02",
            "DEDA_M_HydraB_03",
            "WLB_M_HydraC_01",
            "WLB_M_HydraC_02",
            "ATL_M_LabMutant_01",
            "AYL_M_LabMutant_01",
            "WLA_M_LabMutant_01",
            "WLAN_M_LabMutant_01",
            "WLB_M_LabMutant_01",
            "ATL_M_LabMutant_02",
            "AYL_M_LabMutant_02",
            "AYL_M_LabMutant_03",
            "AYL_M_LabMutant_04",
            "ATL_M_LabMutantLocked_01",
            "AYL_M_LabMutantLocked_01",
            "ATL_M_LabMutantSitting_01",
            "AYL_M_LabMutantSitting_01",
            "AYL_M_LabMutantSitting_02",
            "AYL_M_LabMutantSitting_03",
            "WLAN_M_LesserBehemoth_01",
            "WLB_M_LesserBehemoth_01",
            "WLA_M_LumpB_01",
            "SE_M_LumpWhite_01",
            "WLB_M_LurkerA_01",
            "WLB_M_LurkerAUnderGround_01",
            "WLB_M_LurkerB_01",
            "WLB_M_LurkerBUnderGround_01",
            "WLA_M_MiteD_01",
            //"ATL_M_RoadBlockA_01",    // Will likely cause issues because they don't always have solid ground under them
            //"ATL_M_RoadBlockA_02",
            //"SE_M_RoadBlockBWhite_01",
            //"UME_M_RoadBlockA_01",
            //"UME_M_RoadBlockA_02",
            "UME_M_SkullGunner_01",
            "UME_M_SkullGunner_01_Seq",
            "UME_M_SkullGunnerAlone_01",
            "UME_M_SkullGunnerLieDown_01",
            "UME_M_SkullGunnerSitting_01",
            "UME_M_SkullGunnerSitting_02",
            "UME_M_SkullHammer_01",
            "UME_M_SkullHammer_01_Seq",
            "UME_M_SkullHammerAlone_01",
            "UME_M_SkullHammerAlone_02",
            "UME_M_SkullSpear_01",
            "UME_M_SkullSpear_01_Seq",
            "UME_M_SkullSpearAlone_01",
            "UME_M_SkullSpearLieDown_01",
            "UME_M_SkullSpearLieDown_02",
            "UME_M_SkullSpearSitting_01",
            "UME_M_SkullSword_01",
            "UME_M_SkullSword_01_Seq",
            "UME_M_SkullSwordAlone_01",
            "UME_M_SkullSwordLieDown_01",
            "UME_M_SkullSwordSitting_01",
            "DED_M_StatueA_01",
            "DEDN_M_StatueA_01",
            "DED_M_StatueA_02",
            "DED_M_StatueAStanbyToAttack_01",
            "DEDN_M_StatueAStanbyToAttack_01",
            "DED_M_StatueAStanbyToGrab_01",
            "DEDN_M_StatueAStanbyToGrab_01",
            "DED_M_StatueAStanbyToGrab_02",
            "DED_M_StatueAStanbyToNormal_01",
            "DEDN_M_StatueAStanbyToNormal_01",
            "DED_M_StatueAStanbyToNormal_02",
            "DED_M_StatueAStanbyToNormal2_01",
            "DEDN_M_StatueAStanbyToNormal2_01",
            "DED_M_StatueAStanbyToNormal3_01",
            "DEDN_M_StatueAStanbyToNormal3_01",
            "DED_M_StatueB_01",
            "DEDN_M_StatueB_01",
            "DED_M_StatueBStanbyToAttack_01",
            "DEDN_M_StatueBStanbyToAttack_01",
            "DED_M_StatueBStanbyToNormal_01",
            "DEDN_M_StatueBStanbyToNormal_01",
            "DED_M_StatueC_01",
            "DEDA_M_StatueC_01",
            "WLB_M_StatueD_01",
            "WLA_M_SunFlower_01",
            "DEDA_M_TentacleB_01",
            "WLA_M_TentacleB_01",
            "WLB_M_TentacleB_01",
            "WLA_M_TentacleBGround_01",
            "WLB_M_TentacleBGround_01",
            "WLA_M_TentacleBGround_02",
            //"SE_M_TurretLaser_01",    // Probably ignore these since most enemies won't do anything in their stead
            //"SE_M_TurretLaser_02",
            //"SE_M_TurretLaser_03",
            //"WLA_M_TurretLaserB_01",
            //"WLB_M_TurretLaserB_01",
            //"WLB_M_TurretLaserC_01",
            //"NST_M_VipGuard_01",      // There's no point to replacing them
            //"NST_M_VipGuard_02",
            //"NST_M_VipGuard_03",
            //"NST_M_VipGuard_04",
            //"NST_M_VipGuard_05"
        }},

        {EnemyRank.Animal, new[]{
            "ATL_M_Antlion_01",
            "AYL_M_Antlion_01",
            "DED_M_Antlion_01",
            "DEDA_M_Antlion_01",
            "ATL_M_Antlion_02",
            "AYL_M_Antlion_02",
            "DED_M_Antlion_02",
            "DEDA_M_Antlion_02",
            "AYL_M_Antlion_03",
            "DED_M_Antlion_03",
            "DEDA_M_Antlion_03",
            "AYL_M_Antlion_04",
            "AYL_M_AntlionB_01",
            "DED_M_AntlionB_01",
            "DEDN_M_AntlionB_01",
            "AYL_M_AntlionB_02",
            "WLA_M_AntlionE_01",
            "WLB_M_AntlionE_01",
            "WLA_M_AntlionE_02",
            "WLB_M_AntlionE_02",
            "WLA_M_AntlionE_03",
            "WLA_M_AntlionF_01",
            "WLB_M_AntlionF_01",
            "WLA_M_AntlionF_02",
            "WLB_M_AntlionF_02",
            "SE_M_AntlionWhite_01",
            "ATL_M_BodyBag_01",
            "AYL_M_BodyBag_01",
            "WLAN_M_BodyBag_01",
            "AYL_M_BodyBag_02",
            "AYL_M_BodyBagDead_01",
            "ATL_M_BodyBagSummonedByHunchback_01",
            "AYL_M_BodyBagSummonedByHunchback_01",
            "WLA_M_BodyBagSummonedByHunchback_01",
            "WLAN_M_BodyBagSummonedByHunchback_01",
            "WLB_M_BodyBagSummonedByHunchback_01",
            "ATL_M_BodyBagSummonedByMaelstrom_01",
            "AYL_M_BodyBagSummonedByMaelstrom_01",
            "SE_M_BotSupporter_01",
            "SE_M_BotUpperBody_01",
            "SE_M_DollHead_01",
            "SE_M_DollHead_02",
            "WLB_M_LesserLurker_01",
            "WLB_M_LesserLurkerDetect_01",
            "WLB_M_LesserLurkerDig_01",
            "DEDA_M_MiteA_01",
            "UME_M_MiteA_01",
            "UME_M_MiteB_01",
            "WLA_M_MiteC_01",
            "UME_M_Skulling_01",
            "UME_M_SkullingToAll_01",
            "UME_M_SkullingToAll_03",
            "UME_M_SkullingToGunner_01",
            "UME_M_SkullingToSpear_01",
            "UME_M_SkullingToSword_01",
            "UME_M_SkullingWithGunner_01",
            "UME_M_SkullingWithHammer_01",
            "UME_M_SkullingWithHammer_02",
            "UME_M_SkullingWithSpear_01",
            "UME_M_SkullingWithSword_01",
            "SE_M_TentacleWhite_01",
            "SE_M_TentacleWhiteGround_01",
            "SD_M_ThornHead_01",
            "WLB_M_ThornHead_01",
            "SD_M_ThornHead_02"
        }}

    };

    public static readonly Dictionary<EnemyRank, string[]> EnemiesToPlace = new(){

        {EnemyRank.Boss, new[]{
            "CHAL_M_Scarlet_01",
            "CHAL_XION_M_Mann_01",
            //"ATL_M_Maelstrom_01",     // Not replaced so don't place them either
            //"AYL_M_Maelstrom_01",
            "DEDA_M_GrubShooterElite_01",
            "DED_M_GorillaB_01",
            "DED_M_GrubShooterElite_01",
            "DED_M_Opener_01",
            //"NST_M_ElderPhase1_01",   // Not a real boss fight, exclude him for now
            "NST_M_ElderPhase2_01",
            "NST_M_ExoSuit_01",
            "NST_M_Raven_01",
            "SD_M_HedgeBoarBrute_01",
            "SE_M_Crawler_01",
            "SE_M_Marionette_01",
            "SE_M_WeaponMasterA_01",
            "SE_M_WeaponMasterB_01",
            "UME_M_Sawshark_01",
            "UME_M_SkullJuggernaut_01",
            "UME_M_Tachy_01",
            //"WLAN_M_SkullJuggernaut_01",      // Not sure what this is
            "WLA_M_GorillaBBrokenHead_01",
            "WLA_M_GrubShooterEliteB_01",
            "WLA_M_HedgeBoarBrute_01",
            "WLA_M_RoyalGuardFemale_01",
            "WLB_M_Behemoth_01",
            "WLB_M_OpenerWasteland_01",
            "WLB_M_RoyalGuardFemale_01",
            "WLB_M_SawsharkWasteland_01",
            "XION_M_RavenBeast_01"
        }},

        {EnemyRank.Normal, new[]{
            "DED_M_AntlionC_01",
            //"DEDN_M_AntlionC_01",     // DEDN is unused?
            "WLA_M_AntlionC_01",
            "DED_M_AntlionC_02",
            "WLA_M_AntlionC_02",
            "WLB_M_AntlionD_01",
            "WLB_M_AntlionD_02",
            "AYL_M_BarnacleA_01",
            "DED_M_BarnacleA_01",
            "DEDA_M_BarnacleA_01",
            "UME_M_BarnacleA_01",
            //"WLAN_M_BarnacleA_01",    // WLAN is unused?
            "AYL_M_BarnacleA_02",
            "DEDA_M_BarnacleA_02",
            "DEDA_M_BarnacleA_03",
            //"SD_M_Beholder_01",       // Broken AI because of tutorial checks
            "WLA_M_Beholder_01",
            //"SD_M_Beholder_02",       // Broken AI because of tutorial checks
            "SE_M_BotAnimal_01",
            "SE_M_BotAnimal_02",
            "SE_M_BotAnimal_03",
            "SE_M_BotAttacker_01",
            "SE_M_BotAttacker_02",
            "SE_M_BotAttacker_03",
            "SE_M_BotCommon_01",
            "SE_M_BotCommon_02",
            "SE_M_BotCommon_03",
            "SE_M_BotDefense_01",
            "SE_M_BotDefense_02",
            "SE_M_BotDefense_03",
            "SE_M_BotDefense_04",
            "SE_M_BotRange_01",
            "DED_M_ClriketA_01",
            "DED_M_ClriketADash_01",
            "DEDA_M_ClriketADash_01",
            "UME_M_ClriketADash_01",
            "DED_M_ClriketAGround_01",
            "DED_M_ClriketB_01",
            "DEDA_M_ClriketB_01",
            "DED_M_ClriketB_02",
            "DEDA_M_ClriketB_02",
            "DED_M_ClriketB_03",
            "DEDA_M_ClriketB_03",
            "DED_M_ClriketB_04",
            "DED_M_ClriketBBlitz_01",
            "DEDA_M_ClriketBBlitz_01",
            //"DEDN_M_ClriketBBlitz_01",    // DEDN is unused?
            "DED_M_ClriketBChain_01",
            "DEDA_M_ClriketBChain_01",
            //"DEDN_M_ClriketBChain_01",    // DEDN is unused?
            "UME_M_ClriketBChain_01",
            "DED_M_ClriketBGround_01",
            "DEDA_M_ClriketBGround_01",
            //"DED_M_ClriketBTutorial_01",      // Exclude it because it triggers some sort of tutorial
            "DED_M_ClriketCFear_01",
            "DEDA_M_ClriketCFear_01",
            //"DEDN_M_ClriketCFear_01",    // DEDN is unused?
            "UME_M_ClriketCFear_01",
            "DED_M_ClriketCGrab_01",
            "DEDA_M_ClriketCGrab_01",
            //"DEDN_M_ClriketCGrab_01",    // DEDN is unused?
            "UME_M_ClriketCGrab_01",
            "DEDA_M_Cocoon_01",
            "WLA_M_DroidOld_01",
            "WLB_M_DroidOld_01",
            "WLA_M_DroidTurret_01",
            "WLB_M_DroidTurret_01",
            "WLA_M_DroidTurret_02",
            "WLA_M_DroidTurretStanbyToNormal_01",
            "WLB_M_DroidTurretStanbyToNormal_01",
            "DED_M_GrubDash_01",
            "DEDA_M_GrubDash_01",
            "DEDA_M_GrubDash_02",
            "WLA_M_GrubDashB_01",
            "DEDA_M_GrubDashWithBoss_01",
            "WLA_M_HedgeBoarA_01",
            //"WLAN_M_HedgeBoarA_01",    // WLAN is unused?
            "WLA_M_HedgeBoarB_01",
            //"WLAN_M_HedgeBoarB_01",    // WLAN is unused?
            "ATL_M_HunchbackA_01",
            "AYL_M_HunchbackA_01",
            "WLA_M_HunchbackA_01",
            //"WLAN_M_HunchbackA_01",    // WLAN is unused?
            "WLB_M_HunchbackA_01",
            "ATL_M_HunchbackASitting_01",
            "AYL_M_HunchbackASitting_01",
            "ATL_M_HunchbackB_01",
            "AYL_M_HunchbackB_01",
            "WLA_M_HunchbackB_01",
            //"WLAN_M_HunchbackB_01",    // WLAN is unused?
            "WLB_M_HunchbackB_01",
            "AYL_M_HunchbackB_02",
            "AYL_M_HunchbackBRangeOnly_01",
            "ATL_M_HunchbackBSitting_01",
            "AYL_M_HunchbackBSitting_01",
            "DED_M_Hydra_01",
            "DEDA_M_Hydra_01",
            "DEDA_M_Hydra_02",
            "DED_M_HydraB_01",
            "DEDA_M_HydraB_01",
            //"DEDN_M_HydraB_01",    // DEDN is unused?
            "DEDA_M_HydraB_02",
            "DEDA_M_HydraB_03",
            "WLB_M_HydraC_01",
            "WLB_M_HydraC_02",
            "ATL_M_LabMutant_01",
            "AYL_M_LabMutant_01",
            "WLA_M_LabMutant_01",
            //"WLAN_M_LabMutant_01",    // WLAN is unused?
            "WLB_M_LabMutant_01",
            "ATL_M_LabMutant_02",
            "AYL_M_LabMutant_02",
            "AYL_M_LabMutant_03",
            "AYL_M_LabMutant_04",
            "ATL_M_LabMutantLocked_01",
            "AYL_M_LabMutantLocked_01",
            "ATL_M_LabMutantSitting_01",
            "AYL_M_LabMutantSitting_01",
            "AYL_M_LabMutantSitting_02",
            "AYL_M_LabMutantSitting_03",
            //"WLAN_M_LesserBehemoth_01",    // WLAN is unused?
            "WLB_M_LesserBehemoth_01",
            "WLA_M_LumpB_01",
            "SE_M_LumpWhite_01",
            "WLB_M_LurkerA_01",
            //"WLB_M_LurkerAUnderGround_01",        // Spawns out of reach and never surfaces
            "WLB_M_LurkerB_01",
            //"WLB_M_LurkerBUnderGround_01",        // Spawns out of reach and never surfaces
            "WLA_M_MiteD_01",
            "UME_M_SkullGunner_01",
            //"UME_M_SkullGunner_01_Seq",       // Cutscene variant
            "UME_M_SkullGunnerAlone_01",
            //"UME_M_SkullGunnerLieDown_01",        // Never becomes active / hittable
            //"UME_M_SkullGunnerSitting_01",        // Never becomes active / hittable
            //"UME_M_SkullGunnerSitting_02",        // Never becomes active / hittable
            "UME_M_SkullHammer_01",
            //"UME_M_SkullHammer_01_Seq",       // Cutscene variant
            "UME_M_SkullHammerAlone_01",
            "UME_M_SkullHammerAlone_02",
            "UME_M_SkullSpear_01",
            //"UME_M_SkullSpear_01_Seq",       // Cutscene variant
            "UME_M_SkullSpearAlone_01",
            //"UME_M_SkullSpearLieDown_01",     // Never becomes active / hittable
            //"UME_M_SkullSpearLieDown_02",     // Never becomes active / hittable
            //"UME_M_SkullSpearSitting_01",     // Never becomes active / hittable
            "UME_M_SkullSword_01",
            //"UME_M_SkullSword_01_Seq",       // Cutscene variant
            "UME_M_SkullSwordAlone_01",
            //"UME_M_SkullSwordLieDown_01",     // Never becomes active / hittable
            //"UME_M_SkullSwordSitting_01",     // Never becomes active / hittable
            "DED_M_StatueA_01",
            //"DEDN_M_StatueA_01",    // DEDN is unused?
            "DED_M_StatueA_02",
            "DED_M_StatueAStanbyToAttack_01",
            //"DEDN_M_StatueAStanbyToAttack_01",    // DEDN is unused?
            "DED_M_StatueAStanbyToGrab_01",
            //"DEDN_M_StatueAStanbyToGrab_01",    // DEDN is unused?
            "DED_M_StatueAStanbyToGrab_02",
            "DED_M_StatueAStanbyToNormal_01",
            //"DEDN_M_StatueAStanbyToNormal_01",    // DEDN is unused?
            "DED_M_StatueAStanbyToNormal_02",
            "DED_M_StatueAStanbyToNormal2_01",
            //"DEDN_M_StatueAStanbyToNormal2_01",    // DEDN is unused?
            "DED_M_StatueAStanbyToNormal3_01",
            //"DEDN_M_StatueAStanbyToNormal3_01",    // DEDN is unused?
            "DED_M_StatueB_01",
            //"DEDN_M_StatueB_01",    // DEDN is unused?
            "DED_M_StatueBStanbyToAttack_01",
            //"DEDN_M_StatueBStanbyToAttack_01",    // DEDN is unused?
            "DED_M_StatueBStanbyToNormal_01",
            //"DEDN_M_StatueBStanbyToNormal_01",    // DEDN is unused?
            "DED_M_StatueC_01",
            "DEDA_M_StatueC_01",
            "WLB_M_StatueD_01",
            "WLA_M_SunFlower_01",
            "DEDA_M_TentacleB_01",
            "WLA_M_TentacleB_01",
            "WLB_M_TentacleB_01",
            //"WLA_M_TentacleBGround_01",       // Disappears underground and never surfaces
            //"WLB_M_TentacleBGround_01",       // Disappears underground and never surfaces
            //"WLA_M_TentacleBGround_02",       // Disappears underground and never surfaces
            //"SE_M_TurretLaser_01",       // AI does not work
            //"SE_M_TurretLaser_02",       // AI does not work
            //"SE_M_TurretLaser_03",       // AI does not work
            //"WLA_M_TurretLaserB_01",       // AI does not work
            //"WLB_M_TurretLaserB_01",       // AI does not work
            //"WLB_M_TurretLaserC_01",       // AI does not work
            "NST_M_VipGuard_01",
            "NST_M_VipGuard_02",
            "NST_M_VipGuard_03",
            "NST_M_VipGuard_04",
            "NST_M_VipGuard_05"
        }},

        {EnemyRank.Animal, new[]{
            //"ATL_M_Antlion_01",   // Has extra effects we don't want
            //"AYL_M_Antlion_01",
            "DED_M_Antlion_01",
            "DEDA_M_Antlion_01",
            //"ATL_M_Antlion_02",   // Has extra effects we don't want
            //"AYL_M_Antlion_02",
            "DED_M_Antlion_02",
            "DEDA_M_Antlion_02",
            //"AYL_M_Antlion_03",   // Has extra effects we don't want
            "DED_M_Antlion_03",
            "DEDA_M_Antlion_03",
            //"AYL_M_Antlion_04",   // Has extra effects we don't want
            //"AYL_M_AntlionB_01",
            "DED_M_AntlionB_01",
            //"DEDN_M_AntlionB_01",    // DEDN is unused?
            //"AYL_M_AntlionB_02",   // Has extra effects we don't want
            "WLA_M_AntlionE_01",
            "WLB_M_AntlionE_01",
            "WLA_M_AntlionE_02",
            "WLB_M_AntlionE_02",
            "WLA_M_AntlionE_03",
            "WLA_M_AntlionF_01",
            "WLB_M_AntlionF_01",
            "WLA_M_AntlionF_02",
            "WLB_M_AntlionF_02",
            "SE_M_AntlionWhite_01",
            "ATL_M_BodyBag_01",
            "AYL_M_BodyBag_01",
            //"WLAN_M_BodyBag_01",    // WLAN is unused?
            "AYL_M_BodyBag_02",
            //"AYL_M_BodyBagDead_01",     // Got softlocked once in ambush event in Eidos 7 which had a bodybag
            //"ATL_M_BodyBagSummonedByHunchback_01",
            //"AYL_M_BodyBagSummonedByHunchback_01",
            //"WLA_M_BodyBagSummonedByHunchback_01",
            //"WLAN_M_BodyBagSummonedByHunchback_01",
            //"WLB_M_BodyBagSummonedByHunchback_01",
            //"ATL_M_BodyBagSummonedByMaelstrom_01",
            //"AYL_M_BodyBagSummonedByMaelstrom_01",
            "SE_M_BotSupporter_01",
            "SE_M_BotUpperBody_01",
            "SE_M_DollHead_01",
            "SE_M_DollHead_02",
            "WLB_M_LesserLurker_01",
            //"WLB_M_LesserLurkerDetect_01",    // Inactive until some event triggers or you get extremely close
            //"WLB_M_LesserLurkerDig_01",       // Spawns out of reach and never surfaces
            "DEDA_M_MiteA_01",
            "UME_M_MiteA_01",
            "UME_M_MiteB_01",
            "WLA_M_MiteC_01",
            "UME_M_Skulling_01",
            "UME_M_SkullingToAll_01",
            "UME_M_SkullingToAll_03",
            "UME_M_SkullingToGunner_01",
            "UME_M_SkullingToSpear_01",
            "UME_M_SkullingToSword_01",
            "UME_M_SkullingWithGunner_01",
            "UME_M_SkullingWithHammer_01",
            "UME_M_SkullingWithHammer_02",
            "UME_M_SkullingWithSpear_01",
            "UME_M_SkullingWithSword_01",
            "SE_M_TentacleWhite_01",
            //"SE_M_TentacleWhiteGround_01",       // Disappears underground and never surfaces
            //"SD_M_ThornHead_01",      // Broken AI because of tutorial checks
            "WLB_M_ThornHead_01",
            //"SD_M_ThornHead_02"       // Broken AI because of tutorial checks
        }}
    
    };

    public static readonly Dictionary<EnemyRank, string[]> EnemyCategoriesToPlace = new(){

        {EnemyRank.Boss, new[]{
            "Scarlet",
            "Mann",
            "Behemoth",
            "Crawler",      // Democrawler
            //"ElderPhase1",
            "ElderPhase2",
            "ExoSuit",
            "Gorilla",      // Gigas
            "GrubShooterElite",     // Corrupter
            "HedgeBoarBrute",
            //"Maelstrom",
            "Marionette",       // Karakuri
            "Opener",       // Abaddon
            "RavenBeast",
            "Raven_",
            "RoyalGuardFemale",
            "Sawshark",     // Stalker
            "SkullJuggernaut",
            "Tachy",
            "WeaponMaster"      // Belial
        }},

        {EnemyRank.Normal, new[]{
            "AntlionC",
            "AntlionD",
            "Barnacle",
            "Beholder",
            "BotAnimal",
            "BotAttacker",
            "BotCommon",
            "BotDefense",
            "BotRange",
            "ClriketA",
            "ClriketB",
            "ClriketC",
            "Cocoon",
            "DroidOld",
            "DroidTurret",
            "GrubDash",
            "GrubDashB",
            "GrubDashWithBoss",
            "HedgeBoarA",
            "HedgeBoarB",
            "HunchbackA",
            "HunchbackB",
            "Hydra",
            "HydraB",
            "HydraC",
            "LabMutant",
            "LesserBehemoth",
            "LumpB",
            "LumpWhite",
            "LurkerA",
            "LurkerB",
            "MiteD",
            "SkullGunner",
            "SkullHammer",
            "SkullSpear",
            "SkullSword",
            "StatueA",
            "StatueB",
            "StatueC",
            "StatueD",
            "SunFlower",
            "TentacleB",
            //"TurretLaser",
            //"TurretLaserB",
            //"TurretLaserC",
            "VipGuard"
        }},

        {EnemyRank.Animal, new[]{
            "Antlion_0",
            "AntlionB",
            "AntlionE",
            "AntlionF",
            "AntlionWhite",
            "BodyBag",
            "BotSupporter",
            "BotUpperBody",
            "DollHead",
            "LesserLurker",
            "MiteA",
            "MiteB",
            "MiteC",
            "Skulling",
            "TentacleWhite",
            "ThornHead"
        }}

    };

    public static readonly Dictionary<EnemyRank, Dictionary<string, string[]>> EnemiesToPlaceOnce = new(){
        
        [EnemyRank.Boss] = new(){
            ["Behemoth"] = ["WLB_M_Behemoth_01"],
            ["Crawler"] = ["SE_M_Crawler_01"],
            //["ElderPhase1"] = ["NST_M_ElderPhase1_01"],
            ["ElderPhase2"] = ["NST_M_ElderPhase2_01"],
            ["ExoSuit"] = ["NST_M_ExoSuit_01"],
            ["Gorilla"] = ["DED_M_GorillaB_01", "WLA_M_GorillaBBrokenHead_01"],
            ["GrubShooterElite"] = ["DED_M_GrubShooterElite_01", "WLA_M_GrubShooterEliteB_01", "DEDA_M_GrubShooterElite_01"],
            ["HedgeBoarBrute"] = ["SD_M_HedgeBoarBrute_01", "WLA_M_HedgeBoarBrute_01"],
            //["Maelstrom"] = ["ATL_M_Maelstrom_01", "AYL_M_Maelstrom_01"],
            ["Mann"] = ["CHAL_XION_M_Mann_01"],
            ["Marionette"] = ["SE_M_Marionette_01"],
            ["Opener"] = ["DED_M_Opener_01", "WLB_M_OpenerWasteland_01"],
            ["RavenBeast"] = ["XION_M_RavenBeast_01"],
            ["Raven_"] = ["NST_M_Raven_01"],
            ["RoyalGuardFemale"] = ["WLA_M_RoyalGuardFemale_01", "WLB_M_RoyalGuardFemale_01"],
            ["Sawshark"] = ["UME_M_Sawshark_01", "WLB_M_SawsharkWasteland_01"],
            ["Scarlet"] = ["CHAL_M_Scarlet_01"],
            ["SkullJuggernaut"] = ["UME_M_SkullJuggernaut_01"],
            ["Tachy"] = ["UME_M_Tachy_01"],
            ["WeaponMaster"] = ["SE_M_WeaponMasterB_01", "SE_M_WeaponMasterA_01"]
        }
    };

    public static readonly Dictionary<string, string[]> EnemyRequirements = new(){
        ["GunRequired"] = ["Maelstrom", "RavenBeast", "ElderPhase2", "ExoSuit"],
        ["LargeArena"] = ["RavenBeast", "ElderPhase2"],
        ["PreferForOptionalSpawns"] = ["DEDA_M_GrubShooterElite_01", "WLA_M_GrubShooterEliteB_01", "SD_M_HedgeBoarBrute_01", "AYL_M_Maelstrom_01", "DED_M_Opener_01", "WLA_M_RoyalGuardFemale_01", "SE_M_WeaponMasterB_01"],
        ["DontPlaceInClippingSpawns"] = ["Gorilla", "Tachy"],
        ["DontPlaceInSpecialSpawns"] = ["Tentacle", "Cocoon"]
    };

    public static readonly Dictionary<string, string[]> spawnEventCategories = new(){
        // RavenBeast causes lots of lag in WLB_10_E_CharS_037 and one of the projectiles is somewhat likely to end up in the wall. Consider adding to SmallArena
        ["BeforeGun"] = ["SD_10_E_CharS_026", "DED10_E_CharS_003", "DED20_E_CharS_015", "DED30_E_CharS_027"],
        ["NoGun"] = ["SE_08_E_CharS_004"],
        ["SmallArena"] = ["DED20_E_CharS_015", "WLA_40_E_CharS_098", "ME_03_E_CharS_018", "ME_05_E_CharS_017", "SE_04_E_CharS_001", "SE_06_E_CharS_001", "SE_08_E_CharS_004"],
        ["AvoidableFight"] = ["SD_10_E_CharS_026", "WLA_40_E_CharS_098", "WLA_40_E_CharS_073", "WLA_40_E_CharS_076", "WLB_30_E_CharS_002", "WLB_50_E_CharS_001", "DED40_E_CharS_055"],
        ["GroundClipping"] = ["WLA_30_E_CharS_025", "SE_04_E_CharS_001", "Xion_21_E_CharS_001"],
        ["SpecialSpawn"] = [
            // Tutorial Beholder spawns make tentacles clip into the ground
            "SD_10_E_CharS_074",
            "SD_10_E_CharS_059",
            "SD_10_E_CharS_057",
            "SD_10_E_CharS_056",
            "SD_10_E_CharS_055",
            "SD_10_E_CharS_053",
            "SD_10_E_CharS_052",
            "SD_10_E_CharS_051",
            "SD_10_E_CharS_050",
            "SD_10_E_CharS_049",
            // Eidos 7 ambush spawns can softlock if replaced by tentacles since the enemies have to move into position
            "DED10_E_CharS_134",
            "DED10_E_CharS_132",
            "DED10_E_CharS_131",
            "DED10_E_CharS_130",
            "DED10_E_CharS_128",
            "DED10_E_CharS_127",
            "DED10_E_CharS_125",
            "DED10_E_CharS_124",
            "DED10_E_CharS_040",
            "DED10_E_CharS_037",
            // Laser battle arena spawns can softlock if replaced by tentacles since they need to fall down from above for example
            "ATL_03_E_CharS_001",
            "ATL_03_E_CharS_002",
            "ATL_03_E_CharS_003",
            "ATL_03_E_CharS_005",
            "ATL_03_E_CharS_030",
            "ATL_03_E_CharS_006",
            "ATL_03_E_CharS_007",
            "ATL_03_E_CharS_022",
            "ATL_03_E_CharS_013",
            "ATL_03_E_CharS_017",
            "ATL_03_E_CharS_018",
            "ATL_03_E_CharS_021",
            "ATL_03_E_CharS_016",
            "ATL_03_E_CharS_019",
            "ATL_03_E_CharS_020",
            "ATL_03_E_CharS_023",
            // Spawn in front of hypertube generator clips into the ground when replaced by tentacle
            "SE_02_E_CharS_010",
        ]
    };

    public static readonly List<string> EnemyPropertiesToRetain = [
        // Things to retain from replaced enemy: Combat stats, player detection range, loot drops, difficulty scaling group
        // Combat stats are only relevant for bosses as other enemies are scaled specifically
        //"Rank",
        "MaxHP",
        "MaxShield",
        "PhysicAttackPower",
        "RangeAttackPower",
        "ShieldAttackPower",
        "StaminaAttackPower",
        "BaseDamageReductionByShield",
        "DamageReductionPerShieldBock",
        "ShieldRegenPerSecond",
        "ShieldRegenPerSecondWhenBattle",
        "StaminaRegenPerSecond",
        "HPRegenPerSecond",
        "CriticalPercentage",
        "CriticalValueRate",
        "ShieldIgnorePercentage",
        "TargetFilterRadius",
        "ProjectileTargetFilterRadius",
        //"DifficultyStatGroupAlias",
        "DefaultDetectAIAlias",
        "NarrowDetectAIAlias",
        "DetectViewingSocketName",
        "AIAuditorySenseRadius",
        "AIAuditorySenseDecibel",
        "AIAuditorySenseDuration",
        "HitDefenseLevel",
        "RewardGroupAlias",
        "RewardSpawnBucketType",
        "RewardOverrideSaveType",
        "RewardFormationAssetPath",
    ];

    public static readonly Dictionary<string, Dictionary<string, List<float>>> AverageEnemyStats = new(){
        ["Animal"] = new(){
            ["SD"] = [1200, 80, 100, 100, 40, 1, 0.2f],
            ["DED"] = [1690, 82, 150, 150, 52, 1, 0.2f],
            ["WLA"] = [2000, 84, 180, 180, 54, 1, 0.2f],
            ["ATL"] = [384, 24, 270, 270, 103, 1, 0.2f],
            ["ME"] = [2800, 88, 260, 260, 58, 1, 0.2f],
            ["WLB"] = [3200, 90, 300, 300, 60, 1, 0.2f],
            ["AYL"] = [1550, 70, 335, 335, 96, 1, 0.2f],
            ["DED40"] = [4000, 94, 380, 380, 64, 1, 0.2f],
            ["SE"] = [4400, 96, 420, 420, 66, 1, 0.2f],
        },
        ["Normal1"] = new(){
            ["SD"] = [2000, 100, 200, 200, 45, 2, 0],
            ["DED"] = [3360, 205, 360, 360, 62, 2, 0.15f],
            ["WLA"] = [4900, 210, 280, 280, 64, 2, 0.15f],
            ["ATL"] = [4390, 230, 330, 330, 72, 2, 0.15f],
            ["ME"] = [5040, 220, 540, 540, 68, 2, 0.15f],
            ["WLB"] = [8400, 270, 400, 400, 70, 2, 0.15f],
            ["AYL"] = [6340, 230, 470, 470, 72, 2, 0.15f],
            ["DED40"] = [8640, 282, 720, 720, 74, 2, 0.15f],
            ["SE"] = [13650, 336, 520, 520, 76, 2, 0.15f],
        },
        ["Normal2"] = new(){
            ["SD"] = [4200, 240, 240, 240, 56, 3, 0.00f],
            ["DED"] = [6500, 340, 390, 390, 72, 3, 0.12f],
            ["WLA"] = [8500, 380, 480, 480, 74, 3, 0.12f],
            ["ATL"] = [8260, 285, 430, 430, 72, 3, 0.12f],
            ["ME"] = [12500, 460, 660, 660, 78, 3, 0.12f],
            ["WLB"] = [15660, 600, 750, 750, 80, 3, 0.12f],
            ["AYL"] = [12210, 285, 640, 640, 72, 3, 0.12f],
            ["DED40"] = [22200, 696, 930, 930, 84, 3, 0.12f],
            ["SE"] = [28700, 868, 1020, 1020, 86, 3, 0.12f],
        },
        ["Normal3"] = new(){
            ["SD"] = [7500, 300, 300, 300, 68, 4, 0],
            ["DED"] = [11500, 460, 500, 500, 82, 4, 0.10f],
            ["WLA"] = [15000, 520, 600, 600, 84, 4, 0.11f],
            ["ATL"] = [11860, 320, 600, 600, 90, 4, 0.10f],
            ["ME"] = [22000, 640, 800, 800, 88, 4, 0.10f],
            ["WLB"] = [26010, 840, 900, 900, 90, 4, 0.11f],
            ["AYL"] = [17940, 320, 900, 900, 90, 4, 0.10f],
            ["DED40"] = [39000, 984, 1100, 1100, 94, 4, 0.10f],
            ["SE"] = [63000, 1232, 1200, 1200, 96, 4, 0.10f],
        },
    };

    public static readonly Dictionary<string, List<float>> EnemyStatMultipliers = new(){
        // Animal
        ["BodyBag"] = [1.6f, 3, 1.14f, 1.14f, 1.1f, 1, 1],
        // Normal1
        ["BotRange"] = [0.8f, 1, 1.5f, 1.5f, 1, 1, 1],
        ["StatueD"] = [0.8f, 1, 1.5f, 1.5f, 1, 1, 1],
        // Normal2
        ["SkullSpear"] = [0.8f, 1, 1.5f, 1.5f, 1, 1, 1],
        ["DroidTurret"] = [0.8f, 1, 1.5f, 1.5f, 1, 1, 1],
        ["HedgeBoarB"] = [1.5f, 1, 0.8f, 0.8f, 1, 1, 1],
        ["BarnacleA"] = [1.5f, 1, 0.8f, 0.8f, 1, 1, 1],
        ["Cocoon"] = [1.5f, 1, 0.8f, 0.8f, 1, 1, 1],
        ["BotDefense"] = [1.88f, 1, 0.8f, 0.8f, 1, 1, 1],
        // Normal3
        ["ClriketC"] = [0.8f, 1, 1.5f, 1.5f, 1, 1, 1.2f],
    };

    public static readonly List<string> BossesWithFinishStance = [
        "UME_M_Tachy_01",
        "DED_M_GorillaB_01",
        "UME_M_SkullJuggernaut_01",
        "SE_M_WeaponMasterB_01"
    ];

    public static readonly List<string> BossesWithImmortality = [
        "SD_M_HedgeBoarBrute_01",
        "DED_M_Opener_01",
        "DED_M_GrubShooterElite_01",
        "DED_M_GorillaB_01",
        "WLA_M_RoyalGuardFemale_01",
        "UME_M_Sawshark_01",
        "UME_M_SkullJuggernaut_01",
        "UME_M_Tachy_01",
        "WLB_M_RoyalGuardFemale_01",
        "WLB_M_OpenerWasteland_01",
        "SE_M_WeaponMasterB_01",
        "SE_M_WeaponMasterA_01",
        "SE_M_Marionette_01",
        "SE_M_Crawler_01",
        "NST_M_Raven_01",
        "NST_M_ElderPhase1_01",
        "NST_M_ElderPhase2_01",
        "NST_M_ExoSuit_01",
        "CHAL_XION_M_Mann_01",
        "CHAL_M_Scarlet_01"
    ];

    public static readonly List<string> SpawnsRequiringImmortality = [
        "WLA_30_E_CharS_025",
        "WLB_10_E_CharS_037",
        "Nest_10_E_CharS_003",
        "Nest_10_E_CharS_004",
        "Nest_10_E_CharS_006",
    ];

    public static readonly Dictionary<string, string[]> SpawnsWithEffects = new(){
        ["ME_03_E_CharS_018"] = ["M_Sawshark_Matrix"],
        ["ATL_03_E_CharS_014"] = ["M_Maelstrom_HPDamageReductionRate", "M_Maelstrom_ShieldDamageReductionRate"],
        ["AYL_06_E_CharS_002"] = ["M_Maelstrom_HPDamageReductionRate", "M_Maelstrom_ShieldDamageReductionRate"]
    };

    public static Dictionary<string, int> RelevantSummonEffectIndices = new(){
        {"M_HunchbackA_SummonBodyBag_ATL", 0},
        {"M_HunchbackA_SummonBodyBag_AYL", 0},
        {"M_HunchbackA_SummonBodyBag_WLAN", 0},
        {"M_HunchbackA_SummonBodyBag_WLA", 0},
        {"M_HunchbackA_SummonBodyBag_WLB", 0},
        {"M_HunchbackA_SummonBodyBag_ATL_Sitting", 0},
        {"M_HunchbackA_SummonBodyBag_AYL_Sitting", 0},
        {"M_HunchbackB_SummonBodyBag_ATL", 0},
        {"M_HunchbackB_SummonBodyBag_AYL", 0},
        {"M_HunchbackB_SummonBodyBag_WLAN", 0},
        {"M_HunchbackB_SummonBodyBag_Dead", 0},
        {"M_HunchbackB_SummonBodyBag_WLA", 0},
        {"M_HunchbackB_SummonBodyBag_WLB", 0},
        {"M_HunchbackB_SummonBodyBag_ATL_Sitting", 0},
        {"M_HunchbackB_SummonBodyBag_AYL_Sitting", 0},
        {"M_SkullHammer_SummonSkulling", 0},
        {"M_SkullHammer_SummonSkulling_BySpawn", 0},
        {"M_SkullSword_SummonSkulling", 0},
        {"M_SkullSpear_SummonSkulling", 0},
        {"M_SkullGunner_SummonSkulling", 0},
        {"M_Skulling_SummonHammer", 0},
        {"M_Skulling_SummonHammer2", 0},
        {"M_Skulling_SummonSword", 0},
        {"M_Skulling_SummonGunner", 0},
        {"M_Skulling_SummonSpear", 0},
        {"M_RoadBlockA_SummonSkulling", 0},     // Currently not working because the script ignores these enemies
        {"M_RoadBlockB_SummonDollHead", 0},     // Currently not working because the script ignores these enemies
        {"M_Marionette_SummonDollHead1", 0},
        {"M_Marionette_SummonDollHead2", 0},
        {"M_Marionette_SummonDollHead3", 0},
        {"M_Marionette_SummonDollHead4", 0},
        {"M_Marionette_SummonDollHead5", 0},
        {"M_Marionette_SummonDollHead6", 0},
        {"M_Marionette_SummonDollHead7", 0},
        {"M_Marionette_SummonDollHead8", 0},
        {"M_Marionette_SummonDollHead9", 0},
        {"M_Maelstrom_SummonSingle", 0},
        {"M_Maelstrom_SummonSingle_AYL", 0},
        {"M_Maelstrom_SummonProjectile_Summon", 0},
        {"M_Maelstrom_SummonProjectile_Summon_AYL", 0},
        {"M_Bot_SummonBotUpperBodyReady", 0},        // The effect that summons the enemy is triggered as a chain from this
        {"M_Bot_SummonBotUpperBody", 0}
    };

    public static Dictionary<string, int> BossSpawnIndices = new(){
        // Optional bosses
        {"SD_10_E_CharS_026", 0},   // Brute
        {"WLA_40_E_CharS_098", 0},  // Corrupter 2
        {"WLB_30_E_CharS_002", 0}, // Behemoth
        {"WLB_50_E_CharS_001", 0},  // Abaddon 2
        {"DED40_E_CharS_055", 0},   // Corrupter 3
        {"WLA_40_E_CharS_076", 0},  // Brute 2
        {"WLA_40_E_CharS_073", 0},  // Gigas 2
        // Spawns with more than one restriction
        {"SE_04_E_CharS_001", 0},   // Belial 1
        {"SE_08_E_CharS_004", 0},   // Karakuri
        {"DED20_E_CharS_015", 0},   // Corrupter
        // Spawns with one restriction
        {"WLA_30_E_CharS_025", 0},  // RoyalGuard
        {"ME_05_E_CharS_017", 0},   // Juggernaut
        {"SE_06_E_CharS_001", 0},   // Belial 2
        {"Xion_21_E_CharS_001", 0}, // RavenBeast
        // Spawns with one conditional restriction
        {"ME_03_E_CharS_018", 0},   // Stalker
        {"DED10_E_CharS_003", 0},   // Abaddon
        {"DED30_E_CharS_027", 0},   // Gigas
        // Spawns without restrictions
        {"ME_06_E_CharS_001", 0},  // Tachy
        {"WLB_20_E_CharS_022", 0},  // Stalker 2
        {"WLB_10_E_CharS_037", 0},  // RoyalGuard 2
        {"SE_10_E_CharS_001", 0},   // Democrawler
        {"WLA_10_E_CharS", 0},      // Raven (WLA_10_E_CharS_252)
        {"Nest_10_E_CharS_003", 0}, // Elder phase 1
        {"Nest_10_E_CharS_006", 0},  // Elder phase 2
    };

    public static Dictionary<string, BossBGM> BossBGMs = new(){
        ["CHAL_XION_M_Mann_01"] = new BossBGM(
            "BGMTrack_D2/BGMTrack_D2_Mann.BGMTrack_D2_Mann",
            ["INTRO", "BOSS", "P2"],
            new() { ["M_Mann_Phase2"] = 2 },
            []
        ),
        ["CHAL_M_Scarlet_01"] = new BossBGM(
            "BGMTrack_NIKKE/BGMTrack_NIKKE_Scarlet.BGMTrack_NIKKE_Scarlet",
            ["INTRO", "BOSS", "P3"],
            new() { ["M_Scarlet_Phase2"] = 2 },
            []
        ),
        ["ATL_M_Maelstrom_01"] = new BossBGM(
            "BGMTrack_LAB/BGM_LAB_Zone_01.BGM_LAB_Zone_01",
            ["", "BOSS", ""],
            [],
            new() { ["Subtitle_ATL03_EncounterBoss"] = [-1, 1] }
        ),
        ["AYL_M_Maelstrom_01"] = new BossBGM(
            "BGMTrack_LAB/BGM_LAB_Zone_01.BGM_LAB_Zone_01",
            ["", "BOSS", ""],
            [],
            new() { ["MV_AYL06_Maelstrom"] = [1, -1] }
        ),
        ["DED_M_GrubShooterElite_01"] = new BossBGM(
            "BGMTrack_F02/BGM_F02_Zone_01.BGM_F02_Zone_01",
            ["", "BOSS", ""],
            new() { ["GrubShooter"] = 1 },
            []
        ),
        ["WLA_M_GrubShooterEliteB_01"] = new BossBGM(
            "BGMTrack_E03/BGM_E03_Zone_01.BGM_E03_Zone_01",
            ["", "GRUB", ""],
            new() { ["WASTELAND_GRUBSHOOTER"] = 1 },
            []
        ),
        ["DEDA_M_GrubShooterElite_01"] = new BossBGM(
            "BGMTrack_F02/BGM_F01_Zone_01.BGM_F01_Zone_01",
            ["", "BOSS", ""],
            new() { ["DED40_AreaCVol_001_Enable"] = 1 },
            []
        ),
        ["DED_M_GorillaB_01"] = new BossBGM(
            "BGMTrack_F02/BGM_F02_Zone_10.BGM_F02_Zone_10",
            ["", "BOSS", ""],
            new() { ["GIGAS"] = 1, ["M_GorillaB_Phase2"] = 2 },
            []
        ),
        ["WLA_M_GorillaBBrokenHead_01"] = new BossBGM(
            "BGMTrack_E03/BGM_E03_Zone_01.BGM_E03_Zone_01",
            ["", "GIGAS", ""],
            new() { ["WLA_GIGAS"] = 1, ["M_GorillaBBrokenHead_Phase2"] = 2 },
            []
        ),
        ["DED_M_Opener_01"] = new BossBGM(
            "BGMTrack_F02/BGM_F02_Zone_01.BGM_F02_Zone_01",
            ["BOSS_INTRO", "BOSS", "Abaddon_P2"],
            new() { ["ABADDON_INTRO"] = 0, ["ABADDON"] = 1, ["M_Opener_Phase2"] = 2 },
            []
        ),
        ["WLB_M_OpenerWasteland_01"] = new BossBGM(
            "BGMTrack_E05/BGM_E05_Zone_01.BGM_E05_Zone_01",
            ["", "ABADDON", "ABADDON_P2"],
            new() { ["ABADDON_DESERT"] = 1, ["M_OpenerWasteland_Phase2"] = 2 },
            []
        ),
        ["NST_M_ElderPhase1_01"] = new BossBGM(
            "BGMTrack_C05/BGM_C05_Zone_01.BGM_C05_Zone_01",
            ["ELDER_INTRO", "ELDER_P1", ""],
            new() { ["ELDER_INTRO"] = 0, ["ELDER_P1"] = 1 },
            []
        ),
        ["NST_M_ElderPhase2_01"] = new BossBGM(
            "BGMTrack_C05/BGM_C05_Zone_01.BGM_C05_Zone_01",
            ["ELDER_P2_INTRO", "ELDER_P2", "ELDER_P3"],
            new() { ["ELDER_P2_INTRO"] = 0, ["ELDER_P2_INTRO2"] = 0, ["ELDER_P2"] = 1, ["ELDER_P2_RE"] = 1, ["ELDER_P3"] = 2, ["M_ElderPhase2_Phase3"] = 2 },
            []
        ),
        ["NST_M_ExoSuit_01"] = new BossBGM(
            "BGMTrack_C05/BGM_C05_Zone_01.BGM_C05_Zone_01",
            ["LILY_EXO_INTRO", "LILY_EXO_P1", "LILY_EXO_P2"],
            new() { ["LILY_EXO_P1"] = 1, ["LILY_EXO_P2"] = 2, ["M_ExoSuit_Phase3"] = 2 },
            []
        ),
        ["NST_M_Raven_01"] = new BossBGM(
            "BGMTrack_C05/BGM_C05_Zone_00.BGM_C05_Zone_00",
            ["RAVEN", "BOSS", "P2"],
            new() { ["RAVEN2"] = 0, ["M_Raven_Phase2"] = 2 },
            new() { ["MV_Nest_Intro"] = [0, 1], ["MV_Nest_RavenBattle"] = [-1, 2] }
        ),
        ["SD_M_HedgeBoarBrute_01"] = new BossBGM(
            "BGMTrack_G03/BGM_G03_Zone_01.BGM_G03_Zone_01",
            ["INTRO", "BOSS", ""],
            [],
            new() { ["MV_SD20_BruteIntro_Master"] = [0, 1] }
        ),
        ["WLA_M_HedgeBoarBrute_01"] = new BossBGM(
            "BGMTrack_E03/BGM_E03_Zone_Sinkhole.BGM_E03_Zone_Sinkhole",
            ["", "BRUTE", "BRUTE_P2"],
            new() { ["BRUTE"] = 1, ["M_HedgeBoarBrute_Phase2"] = 2 },
            []
        ),
        ["SE_M_Crawler_01"] = new BossBGM(
            "BGMTrack_B07/BGM_B07_Zone_10.BGM_B07_Zone_10",
            ["INTRO", "BOSS", "P3"],
            new() { ["SE_Zone"] = 1, ["M_Crawler_Phase2"] = 1, ["M_Crawler_Phase3"] = 2 },   // Couldn't find BOSS trigger
            []
        ),
        ["SE_M_Marionette_01"] = new BossBGM(
            "BGMTrack_B07/BGM_B07_Zone_08.BGM_B07_Zone_08",
            ["INTRO", "BOSS", "P2"],
            new() { ["KARAKURI_ENTER"] = 0, ["M_Marionette_Phase2"] = 2 },
            new() { ["SE08_01_EliteNative_Entrance"] = [0, 1] }
        ),
        ["SE_M_WeaponMasterA_01"] = new BossBGM(
            "BGMTrack_B07/BGM_B07_Zone_04.BGM_B07_Zone_04",
            ["INTRO", "BOSS", "P2"],
            new() { ["SE_06_AreaCVol_001_Enable"] = 1, ["M_WeaponMasterA_Phase2"] = 2, ["M_WeaponMasterA_Phase3"] = 2 },
            []
        ),
        ["SE_M_WeaponMasterB_01"] = new BossBGM(
            "BGMTrack_B07/BGM_B07_Zone_02.BGM_B07_Zone_02",
            ["WAVE", "BOSS", ""],
            new() { ["Zone_SE_03"] = 0, ["BELIAL_01"] = 1 },
            []
        ),
        ["UME_M_Sawshark_01"] = new BossBGM(
            "BGMTrack_Matrix_XI/BGM_ME_ZONE_03.BGM_ME_ZONE_03",
            ["INTRO", "BOSS", "P2"],
            new() { ["STALKER_INTRO"] = 0, /*["ME_03_AreaCVol_003_Enable"] = 1,*/ ["M_Sawshark_Phase2"] = 2 },
            new() { ["MV_ME03_EliteNative_Entrance"] = [0, 1] }
        ),
        ["WLB_M_SawsharkWasteland_01"] = new BossBGM(
            "BGMTrack_E05/BGM_E05_Zone_01.BGM_E05_Zone_01",
            ["", "STALKER", "STALKER_P2"],
            new() { ["DESERT_STALKER"] = 1, ["M_SawsharkWasteland_Phase2"] = 2 },
            []
        ),
        ["UME_M_SkullJuggernaut_01"] = new BossBGM(
            "BGMTrack_Matrix_XI/BGM_ME_ZONE_04.BGM_ME_ZONE_04",
            ["INTRO", "BOSS", "P2"],
            new() { ["ME_05_AreaCVol_001_Enable"] = 1, ["JUGGERNAUT_INTRO"] = 0, ["M_SkullJuggernaut_Phase2"] = 2 },
            new() { ["MV_ME05_EliteNative_Entrance_Main"] = [0, 1] }
        ),
        ["UME_M_Tachy_01"] = new BossBGM(
            "BGMTrack_Matrix_XI/BGM_ME_ZONE_06.BGM_ME_ZONE_06",
            ["INTRO", "BOSS", "BOSS"],  // WARNING - Special case: Tachy Phase 2 uses BOSS as well but with a new BGMTrack (ZONE_07)
            new() { ["TACHY_INTRO"] = 0, ["M_Tachy_Phase3"] = 2 },
            new() { ["MV_ME06_Tachy_Entrance_Main"] = [0, 1] }
        ),
        ["WLA_M_RoyalGuardFemale_01"] = new BossBGM(
            "BGMTrack_E03/BGM_E03_Zone_01.BGM_E03_Zone_01",
            ["", "QUIEL", ""],
            new() { ["WLA_30_AreaCVol_001_Enable"] = 1 },
            []
        ),
        ["WLB_M_RoyalGuardFemale_01"] = new BossBGM(
            "BGMTrack_E05/BGM_E05_Zone_01.BGM_E05_Zone_01",
            ["", "SHAEL", ""],
            new() { ["WLB_10_AreaCVol_001_Enable"] = 1, ["M_RoyalGuardFemale_Phase2"] = 2 },
            []
        ),
        ["WLB_M_Behemoth_01"] = new BossBGM(
            "BGMTrack_E05/BGM_E05_Zone_01.BGM_E05_Zone_01",
            ["", "BEHEMOTH", ""],
            new() { ["DESERT_BEHEMOTH"] = 1, ["M_Behemoth_Phase2"] = 2 },
            []
        ),
        ["XION_M_RavenBeast_01"] = new BossBGM(
            "BGMTrack_E04/BGMTrack_E04_Xion_Raven.BGMTrack_E04_Xion_Raven",
            ["INTRO", "BOSS", "P3"],
            new() { ["RAVEN_INTRO"] = 0, ["RAVEN_INTRO_02"] = 0, ["RAVEN"] = 1, ["M_RavenBeast_Phase2"] = 2, ["M_RavenBeast_Phase3"] = 2 },
            []
        ),
    };

    // Lists to modify at runtime
    public static Dictionary<string, string[]> BossesToPlaceOnceTemp = [];
    public static List<StructPropertyData> EffectsToAdd = [];
    public static Dictionary<string, int> SoundEventIds = [];
    public static Dictionary<string, int> SoundEventLevelSequenceIds = [];
    public static List<string> BGMShuffleList = [];
    public static Dictionary<string, string> BossLocations = [];
}