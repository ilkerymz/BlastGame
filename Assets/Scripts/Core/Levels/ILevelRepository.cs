namespace Blast.Core
{
    /// <summary>Where levels come from. The game reads them from Resources; a server could be another source.</summary>
    public interface ILevelRepository
    {
        int LevelCount { get; }

        LevelDefinition GetLevel(int levelNumber);
    }
}