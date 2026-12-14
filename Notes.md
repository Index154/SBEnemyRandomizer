Music replacement testing:
- Nest P1 (Nest_10_E_CharS_003):
    - SD_M_HedgeBoarBrute_01 => Works
    - DED_M_Opener_01 => Works
    - DED_M_GrubShooterElite_01 => Wrong music? Had the default Abaddon music
    - DED_M_GorillaB_01 => Works
    - WLA_M_GorillaBBrokenHead_01 => Vanilla music plays
    - WLA_M_GrubShooterEliteB_01 => Works
    - WLA_M_HedgeBoarBrute_01 => Works
    - WLA_M_RoyalGuardFemale_01 => Works
    - UME_M_Sawshark_01 => Works
    - UME_M_SkullJuggernaut_01 => Works
    - UME_M_Tachy_01 => Works
    - WLB_M_SawsharkWasteland_01 => Works
    - WLB_M_OpenerWasteland_01 => 
    - WLB_M_Behemoth_01 => Works
    - WLB_M_RoyalGuardFemale_01 => 
    - DEDA_M_GrubShooterElite_01 => 
    - SE_M_WeaponMasterB_01 => 
    - SE_M_WeaponMasterA_01 => 
    - SE_M_Marionette_01 => 
    - SE_M_Crawler_01 => 
    - XION_M_RavenBeast_01 => 
    - NST_M_Raven_01 => Works
    - NST_M_ElderPhase2_01 => 
    - NST_M_ExoSuit_01 => Works
    - CHAL_XION_M_Mann_01 => Works
    - CHAL_M_Scarlet_01 => Works
- Nest P2 (Nest_10_E_CharS_006):
    - SD_M_HedgeBoarBrute_01 => Works
    - DED_M_Opener_01 => 
    - DED_M_GrubShooterElite_01 => 
    - DED_M_GorillaB_01 => 
    - WLA_M_GorillaBBrokenHead_01 => 
    - WLA_M_GrubShooterEliteB_01 => Works. Even starts playing during the cutscene (after Opener & Juggernaut)
    - WLA_M_HedgeBoarBrute_01 => 
    - WLA_M_RoyalGuardFemale_01 => 
    - UME_M_Sawshark_01 => 
    - UME_M_SkullJuggernaut_01 => Works after Brute even though the music didn't stop during the cutscene. WLA_RoyalGuard keeps playing. Sawshark 2 music keeps playing
    - UME_M_Tachy_01 => Sawshark keeps playing. Exosuit keeps playing
    - WLB_M_SawsharkWasteland_01 => 
    - WLB_M_OpenerWasteland_01 => 
    - WLB_M_Behemoth_01 => 
    - WLB_M_RoyalGuardFemale_01 => 
    - DEDA_M_GrubShooterElite_01 => 
    - SE_M_WeaponMasterB_01 => 
    - SE_M_WeaponMasterA_01 => 
    - SE_M_Marionette_01 => Raven keeps playing. DED_Grubshooter also keeps playing
    - SE_M_Crawler_01 => 
    - XION_M_RavenBeast_01 => WLA_Grubshooter keeps playing. Tachy keeps playing
    - NST_M_Raven_01 => 
    - NST_M_ElderPhase2_01 => 
    - NST_M_ExoSuit_01 => Works
    - CHAL_XION_M_Mann_01 => WLA_Brute keeps playing
    - CHAL_M_Scarlet_01 =>
    
- Abaddon arena (DED10_E_CharS_003):
    - SD_M_HedgeBoarBrute_01 => 
    - DED_M_Opener_01 => Not possible
    - DED_M_GrubShooterElite_01 => 
    - DED_M_GorillaB_01 => 
    - WLA_M_GorillaBBrokenHead_01 => 
    - WLA_M_GrubShooterEliteB_01 => 
    - WLA_M_HedgeBoarBrute_01 => 
    - WLA_M_RoyalGuardFemale_01 => 
    - UME_M_Sawshark_01 => 
    - UME_M_SkullJuggernaut_01 => 
    - UME_M_Tachy_01 => 
    - WLB_M_SawsharkWasteland_01 => 
    - WLB_M_OpenerWasteland_01 => Not possible
    - WLB_M_Behemoth_01 => 
    - WLB_M_RoyalGuardFemale_01 => 
    - DEDA_M_GrubShooterElite_01 => 
    - SE_M_WeaponMasterB_01 => 
    - SE_M_WeaponMasterA_01 => 
    - SE_M_Marionette_01 => 
    - SE_M_Crawler_01 => 
    - XION_M_RavenBeast_01 => 
    - NST_M_Raven_01 => 
    - NST_M_ElderPhase2_01 => 
    - NST_M_ExoSuit_01 => 
    - CHAL_XION_M_Mann_01 => 
    - CHAL_M_Scarlet_01 =>  

How music is triggered:
    - SoundEventTable contains entries referencing BGMTracks from Game/Sound/SoundAsset/BGMTrack. Some of these events trigger specific eventbattlestates of the track
    - SoundEvents can be triggered by a stance change of an enemy as long as the event has the same name as the stance
    - SoundEvents can be triggered upon a barrier being enabled or disabled if the event follows the naming format `AreaControlVolumeName_Enable` / `AreaControlVolumeName_Disable`
    - The BGM files under Game/Sound/SoundAsset/BGMTrack contain entries for different battle states. Some of them have conditions for characterAlias and rank of the enemy being fought (?). This is where sound cues are triggered which in turn control which theme is actually played
    - There are also SoundEventLevelSequences which directly reference and trigger SoundEvents and are presumably themselves triggered through LevelSequences of the same name. All SoundEvents with names in full uppercase are likely triggered like this
    - A SoundEvent that sets the BGM state to "Auto" would presumably abide by the conditions defined in the BGMTrack (like characterAlias for specific bosses). SoundEvents that force a certain state seem to not care about these conditions
    - "BC" BGMTracks are probably for Boss Challenges

Tachy notes:
    Tachy's charactertable entry has a property "StanceAliasArray" containing the CharacterStance M_Tachy_Finish. The stance comes with a condition of being at 1 HP. Once triggered, this applies the effect Passive_DeathReady which causes Passive_FinishReady and removes immortality. Passive_FinishReady allows for the player to perform the SkillActiveStep P_Eve_Sword_Normal_FinishLinkAttack1_1_Cast1_Tachy (finisher animation thingy) which applies M_Tachy_FinishStart. This triggers the cutscene.
    Applying M_Tachy_Finish to another boss allows it to enter the state ready to be killed and the button prompt is also displayed. But pressing the button does not do anything.

    AI file references SkillCommandTable entry
    SkillCommandTable entry references SkillTable entry
    SkillTable entry references TargetFilterTable entry
    SkillTable entry references CharacterMoveTable entry (validity check)
    SkillTable entry references SkillActiveStepTable (individual sub-steps of skills)
    SkillActiveStepTable entry references others in same file as a chain of events
    SkillActiveStepTable entry references CharacterMoveTable entry (actual movement values)
    SkillActiveStepTable entry determines used animation
    SkillActiveStepTable entry can also apply effects to self (phase change)

    EffectTable entry references CharacterStanceTable entry
    CharacterStanceTable entry lists valid skill names?