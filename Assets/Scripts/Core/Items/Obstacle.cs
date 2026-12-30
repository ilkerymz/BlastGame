using System;

namespace Blast.Core
{
    /// <summary>
    /// An item that has health and is a goal of the level. Subclasses only decide how much
    /// of an incoming damage counts.
    /// </summary>
    public abstract class Obstacle : BoardItem
    {
        public int Health { get; private set; }

        public virtual int RemainingGoal => IsDestroyed ? 0 : 1;

        protected Obstacle(int health)
        {
            Health = health;
        }

        public sealed override bool TakeDamage(Damage damage)
        {
            int effective = Math.Min(GetEffectiveDamage(damage), Health);

            if (effective <= 0)
            {
                return false;
            }

            Health -= effective;
            IsDestroyed = Health == 0;
            return true;
        }

        protected abstract int GetEffectiveDamage(Damage damage);
    }
}