using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ATM test = new ATM(1234, 500);
            bool flag = false;
            while (flag == false)
            {
                Console.Write("Введите пин-код:");
                int input_pin = int.Parse(Console.ReadLine());
                try
                {
                   flag = test.LoginPin(input_pin);
                }
                catch (WrongPing ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                    flag = true;
                }
                
            }
            Console.Write("Введите Значение:");
            decimal input_take = decimal.Parse(Console.ReadLine());
            try
            {
                test.Withdraw(input_take);
            }
            catch (NotenoughMoney ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
                flag = true;
            }

        }
    }
}
