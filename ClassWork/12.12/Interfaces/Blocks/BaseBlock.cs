using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Interfaces.Blocks
{
    internal class BaseBlock : IDamageable
    {
        private double _maxHealth = 10;

        public double Health { get;  set;  }


        public void GetDamage(double amount)
        {
            if (Health <= 0)
            {
                Console.WriteLine("Block already broken!");
            }

            Health -= amount;

            Console.WriteLine("Keep hitting this block to brake it!");

            Thread.Sleep(100);

            Health += _maxHealth;
        }
    }
}
