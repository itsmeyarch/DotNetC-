using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal interface IDamageable
    {
        double Health { get; }
        void GetDamage(double amount);
    }
}