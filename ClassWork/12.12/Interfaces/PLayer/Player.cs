using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Player
{
    internal class Player : IDamageable, IAttack
    {
        private double _damageAmount = 10.6;

        public double Health { get; set; }

        public void Attack(IDamageable target)
        {
            target.GetDamage(_damageAmount);
        }

        public void GetDamage(double amount)
        {
            if (Health <= 0)
            {
                Console.WriteLine("You Lost loshara!");
                //Show deathscreen
                //Restart | Quit
            }

            Health -= amount;

            if (Health <= 0)
            {
                Console.WriteLine("You lost!");
                //Show deathscreen
                //Restart | Quit
            }
        }
    }
}
