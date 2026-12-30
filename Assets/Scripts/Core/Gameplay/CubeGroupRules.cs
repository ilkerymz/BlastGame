namespace Blast.Core
{
    public enum GroupReward
    {
        None,
        Rocket,
        Tnt
    }

    /// <summary>
    /// The only place that knows the group size thresholds. Both the hint on the cubes and the item that is
    /// really created use it, so a hint can never promise something else than what the player gets.
    /// </summary>
    public static class CubeGroupRules
    {
        public const int MinBlastSize = 2;
        public const int MinRocketSize = 4;
        public const int MinTntSize = 6;

        public static bool CanBlast(int groupSize) => groupSize >= MinBlastSize;

        public static GroupReward GetReward(int groupSize)
        {
            if (groupSize >= MinTntSize)
            {
                return GroupReward.Tnt;
            }

            return groupSize >= MinRocketSize ? GroupReward.Rocket : GroupReward.None;
        }
    }
}