using System;

namespace pr9.Classes
{
    public class Knight
    {
        public int Health { get; private set; } = 100;

        public virtual void TakeDamage(int damage)
        {
            if (damage > 0)
                Health = Math.Max(0, Health - damage);
        }
    }
}
