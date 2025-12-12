using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class WrongPing:Exception
    {
        public WrongPing(string message):base(message) { }
    }
}
