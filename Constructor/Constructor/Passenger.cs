using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Passenger : Car
    {
        internal Passenger() : base(5)
        {
            Console.WriteLine("Hello from Van Without");
        }
        internal string name { get; set; }
    }
}
