namespace Blast.Core
{
    public sealed class Cube : BoardItem
    {
        public CubeColor Color { get; }

        public override ItemKind Kind => ItemKind.Cube;
        public override bool CanFall => true;

        public Cube(CubeColor color)
        {
            Color = color;
        }

        public override bool TakeDamage(Damage damage)
        {
            if (damage.Kind != DamageKind.Explosion)
            {
                return false;
            }

            IsDestroyed = true;
            return true;
        }
    }
}