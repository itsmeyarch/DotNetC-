using Interfaces.Blocks;
using Interfaces.Mobs;
using Interfaces.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player.Player player = new Player.Player() { Health = 200 };

            BaseMob mob = new BaseMob() { Health = 4 };
            BaseBlock block = new BaseBlock() { Health = 100 };

            player.Attack(mob);
            player.Attack(block);

            mob.Attack(block);
            mob.Attack(mob);
            mob.Attack(player);
        }
    }
}
