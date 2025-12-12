using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace player
{
    internal class Player
    {
        private int helt;
        public Player(int helt) 
        {
            this.helt = helt;
        }

        public void DM(int DM)
        {

            Console.WriteLine($"Здоровье:{helt}");
            Console.WriteLine($"Получаемый урон:{DM}");

            if (DM >= helt)
            {
                throw new HeroISDEAD("ERROR:Герой УМЕР.");
            }
            else
            {
                helt -= DM;
            }

        }
    }
}
