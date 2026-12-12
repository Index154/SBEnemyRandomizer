namespace SBEnemyRandomizer.src;

public class BossBGM(string BGMPath, List<string> eventBattleStates, Dictionary<string, int> soundEvents, Dictionary<string, List<int>> levelSequenceTriggers)
{
    public readonly string BGMPath = "/Game/Sound/SoundAsset/BGMTrack/" + BGMPath;
    // -1 = Remove, 0 = Intro, 1 = Phase1, 2 = Phase2
    public readonly List<string> eventBattleStates = eventBattleStates;
    public readonly Dictionary<string, int> soundEvents = soundEvents;
    public readonly Dictionary<string, List<int>> levelSequenceTriggers = levelSequenceTriggers;
}