using System.Collections.Generic;
using System.Linq;

namespace Blast.Core
{
    /// <summary>Decides which single explosion a group of adjacent special items creates.</summary>
    public static class ExplosionSelector
    {
        public static IExplosion Select(IReadOnlyList<SpecialItem> group)
        {
            if (group.Count == 1)
            {
                return group[0].CreateExplosion();
            }

            switch (group.Count(item => item is Tnt))
            {
                case 0:
                    return new CrossExplosion(ExplosionKind.RocketRocket, 0);
                case 1:
                    return new CrossExplosion(ExplosionKind.TntRocket, 1);
                default:
                    return new AreaExplosion(ExplosionKind.TntTnt, 3); // 7x7
            }
        }
    }
}