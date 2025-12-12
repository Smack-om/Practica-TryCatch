using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Registrate reg_users = new Registrate();
            while (true)
            {

                Console.Write("Введите логин:");
                string input_login = Console.ReadLine();

                Console.Write("Введите пароль:");
                string input_pass = Console.ReadLine();
                try
                {
                    reg_users.UserReg(input_login, input_pass);

                }
                catch (Waekpass ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (LoginAlreadyExistsException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
            }


        }
    }
}
