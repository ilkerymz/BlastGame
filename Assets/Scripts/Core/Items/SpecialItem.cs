namespace Blast.Core
{
    public abstract class SpecialItem : BoardItem
    {
        public sealed override bool CanFall => true;

        public abstract IExplosion CreateExplosion();

        public sealed override bool TakeDamage(Damage damage)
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