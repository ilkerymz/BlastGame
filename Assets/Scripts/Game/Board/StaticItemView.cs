using Blast.Core;

namespace Blast.Game
{
    /// <summary>For items that always look the same: TNT and Stone.</summary>
    public sealed class StaticItemView : ItemView
    {
        protected override void OnBind(BoardItem item)
        {
        }
    }
}