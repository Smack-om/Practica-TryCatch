using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login3
{
    internal class LoginAlreadyExistsException:Exception
    {
        public LoginAlreadyExistsException(string ms): base (ms) {
        
        }


    }
}
