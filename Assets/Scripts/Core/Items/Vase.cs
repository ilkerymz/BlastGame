namespace Blast.Core
{
    /// <summary>Two hits, falls. One blast never deals more than one damage, however many cubes touch it.</summary>
    public sealed class Vase : Obstacle
    {
        public const int MaxHealth = 2;

        public override ItemKind Kind => ItemKind.Vase;
        public override bool CanFall => true;

        public Vase() : base(MaxHealth)
        {
        }

        protected override int GetEffectiveDamage(Damage damage) => 1;
    }
}