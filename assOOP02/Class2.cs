using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assOOP02
{
    internal struct seatlocation
    {
        public char row;
        public int number;
        public seatlocation(char _row, int _number)
        {
            row = _row;
            number = _number;
        }
        public string toString()
        {
            return $"{row}{number}";
        }
    }
}
