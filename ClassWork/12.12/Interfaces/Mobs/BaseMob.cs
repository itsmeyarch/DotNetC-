using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Mobs
{
    internal class BaseMob : IDamageable , IAttack
    {
        protected double DamageAmount { get; private set;  } = 4.5;

        public double Health { get; set;  }

        public void Attack(IDamageable target)
        {
            if (target.Equals(this))
            {
                Console.WriteLine("Can't attack yourself");
            }

            target.GetDamage(DamageAmount);
        }

        public void GetDamage(double amount)
        {
            if (Health > 0)
            {
                Console.WriteLine("This mob is already dead");
                return;
            }
            Health -= amount;

            if(Health <= 0)
            {
                Console.WriteLine("Mob killed!");
                return;
            }
        }
    }
}