namespace Blast.Core
{
    /// <summary>Persists the progress on the device.</summary>
    public interface IProgressStorage
    {
        int LoadLevelNumber(int defaultValue);

        void SaveLevelNumber(int levelNumber);
    }
}