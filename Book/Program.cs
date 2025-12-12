using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string,bool> test = new Dictionary<string,bool>();
            test.Add("test_book",false);
            test.Add("test2", false);
            Library test_lib = new Library(test);
            try
            {
                test_lib.Take("test2", "Петр");
                test_lib.Take("test2", "катя");
                //test_lib.Return("test2");

            }
            catch (BookAlready ex)
            {
                Console.WriteLine(ex.Message);
            }
            test_lib.Return("test2");
        }
    }
}
