namespace Blast.Core
{
    public sealed class Stone : Obstacle
    {
        public override ItemKind Kind => ItemKind.Stone;
        public override bool CanFall => false;

        public Stone() : base(1)
        {
        }

        protected override int GetEffectiveDamage(Damage damage) => damage.Kind == DamageKind.Explosion ? 1 : 0;
    }
}