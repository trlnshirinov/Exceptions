using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.Exceptions
{
    public class WrongDateIntervalException : Exception
    {
        public WrongDateIntervalException(string message) : base(message) { }
    }
}
