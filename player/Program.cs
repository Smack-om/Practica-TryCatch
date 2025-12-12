using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace player
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Player КИТКОВ = new Player(25);
            try
            {
                КИТКОВ.DM(99999999);
            }
            catch (HeroISDEAD ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
