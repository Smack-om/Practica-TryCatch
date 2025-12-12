using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
    internal class BookAlready: Exception
    {
        public BookAlready(string MS):base(MS) {  }
    }
}
