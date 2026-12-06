public interface IGunGamePanoramaNotifications
{
    bool TryUpdateLeaderRequirements(int slot, ulong steamId, int zeusKillsRemaining, int extraKillsRemaining);
    bool TryShowKnifeStealLimit(int slot, ulong steamId);
}

public sealed class LevelChangedEventArgs : EventArgs
{
    public int Killer { get; }
    public int Level { get; }
    public int Difference { get; }
    public bool KnifeSteal { get; }
    public bool LastLevel { get; }
    public bool Knife { get; }
    public int Victim { get; }

    public LevelChangedEventArgs(int killer, int level, int difference, bool knifeSteal, bool lastLevel, bool knife, int victim)
    {
        Killer = killer;
        Level = level;
        Difference = difference;
        KnifeSteal = knifeSteal;
        LastLevel = lastLevel;
        Knife = knife;
        Victim = victim;
    }
}
