namespace SBEnemyRandomizer.src;

public class BossBGM(string BGMPath, List<string> eventBattleStates, Dictionary<string, int> soundEvents, Dictionary<string, List<int>> levelSequenceTriggers)
{
    public readonly string BGMPath = "/Game/Sound/SoundAsset/BGMTrack/" + BGMPath;
    // eventBattleStates are different for each theme and not all themes have the same amount of states. Generally only intro, phase1 and phase2 are needed so I populate this variable with only 3 strings representing these
    // I represent categories of battleStates with integers for ease of use: 0 = Intro, 1 = Phase1, 2 = Phase2
    public readonly List<string> eventBattleStates = eventBattleStates;
    // soundEvents must be edited to correct the referenced eventBattleStates. The int is the battleState category
    public readonly Dictionary<string, int> soundEvents = soundEvents;
    // levelSequenceTriggers are triggered by cutscenes and can trigger 1 to 2 soundEvents in sequence. I populate the list with one int for both of the possible soundEvent references. The value is the battleState category or -1 if unused
    public readonly Dictionary<string, List<int>> levelSequenceTriggers = levelSequenceTriggers;
}