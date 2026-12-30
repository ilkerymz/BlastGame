using System;

namespace Blast.Core
{
    /// <summary>
    /// 2x2 obstacle with two phases. Its health is a single number: door + chalices.
    /// While the door is closed one source deals exactly 1 damage, whatever it hits. After that every
    /// point of damage collects a chalice.
    /// </summary>
    public sealed class ChaliceBox : Obstacle
    {
        public const int DoorHealth = 1;
        public const int ChaliceCount = 10;

        // The source that opened the door. It has already dealt its one damage, so its remaining hits
        // (the second cell of the same rocket, the other cells of the same TNT) must not collect chalices.
        private int? _doorBreakerSourceId;

        public override ItemKind Kind => ItemKind.ChaliceBox;
        public override bool CanFall => false;
        public override int Width => 2;
        public override int Height => 2;

        public override int RemainingGoal => ChalicesFor(Health);

        private bool IsDoorClosed => Health > ChaliceCount;

        public ChaliceBox() : base(DoorHealth + ChaliceCount)
        {
        }

        public static int ChalicesFor(int health) => Math.Min(health, ChaliceCount);

        protected override int GetEffectiveDamage(Damage damage)
        {
            if (damage.SourceId == _doorBreakerSourceId)
            {
                return 0;
            }

            if (IsDoorClosed)
            {
                _doorBreakerSourceId = damage.SourceId;
                return 1;
            }

            return damage.Amount;
        }
    }
}