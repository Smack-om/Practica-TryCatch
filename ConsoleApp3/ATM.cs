using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class ATM
    {
        private int pass;
        private decimal Start_bal;
        private int count = 2;
        private bool login = false;
        public ATM(int pass,decimal Start_bal) 
        {
            this.pass = pass;
            this.Start_bal = Start_bal;
        }

        public bool LoginPin(int pin)
        {
            if (count > 0 && login == false)
            {
                if (pin == pass)
                {
                    login = true;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Успешный вход.");
                    Console.ResetColor();
                    return  true;
                }
                else
                {
                    count--;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"ERROR: Неверный пин-код, попыток {count + 1}");
                    Console.ResetColor();
                    return false;
                }

            }
            else if (login == true)
            {
                return true;
            }
            throw new WrongPing($"Карта заблокирована.");
            

        }

        public void Withdraw(decimal amount)
        {
            if (login)
            {
                Console.WriteLine($"Баланс:{Start_bal}");
                Console.WriteLine($"Снимаем:{amount}....");
                if (amount > Start_bal)
                {
                    throw new NotenoughMoney($"Ошибка не достаточно средств. Баланс:{Start_bal},Нужно {amount}");
                    
                }
                Start_bal -= amount;
                Console.WriteLine("Успешно снято..");
            }
        }
    }
}
