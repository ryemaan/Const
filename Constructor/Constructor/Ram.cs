using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Ram : Cargo
    {
        internal string x { get; set; }
        internal override double calculate(ref int num1, int num2)
        {
            num1 += 2;
            return base.calculate(ref num1, num2);
        }
    }
}
