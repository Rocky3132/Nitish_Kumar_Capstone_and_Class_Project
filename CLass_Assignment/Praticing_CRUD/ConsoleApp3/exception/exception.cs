using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.exception
{
    public class myexception : Exception
    {
        public myexception(string message) : base(message)
        {
        }
    }
}
