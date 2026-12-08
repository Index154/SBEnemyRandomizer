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