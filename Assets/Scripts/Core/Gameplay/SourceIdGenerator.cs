namespace Blast.Core
{
    /// <summary>Gives every blast and explosion of a game its own identity (see <see cref="Damage.SourceId"/>).</summary>
    public sealed class SourceIdGenerator
    {
        private int _last;

        public int Next() => ++_last;
    }
}