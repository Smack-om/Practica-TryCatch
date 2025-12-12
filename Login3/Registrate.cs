using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login3
{
    internal class Registrate
    {
        Dictionary<string, string> _registrations = new Dictionary<string, string>();
      

        public void UserReg(string login, string pass)
        {
            if (_registrations.ContainsKey(login))
            {
                throw new LoginAlreadyExistsException($"ERROR:Пользователь уже существует.");
          
            }
            if (pass.Length < 6)
            {
                throw new Waekpass($"ERROR:Пароль слишком простой.");
              
            }
            _registrations.Add(login, pass);

        }
    }
}
