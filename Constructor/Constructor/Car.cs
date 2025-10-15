using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Car
    {
        #region constractor

        internal Car()
        {
            Console.WriteLine("From car Without Parameters");
        }

        internal Car(int x)
        {
            Console.WriteLine("From int const");
        }

        internal Car(double y)
        {
            Console.WriteLine("From double const");

        }
        #endregion

        #region feild
        internal string[] item = new string[5];
        internal string this[int x, int y]
        {
            get { return item[x]; }
            set { item[x] = value; }
        }
        internal string name { get; set; }
        internal int year { get; set; }
        internal int weight { get; set; }
        internal string engine { get; set; }
        internal int capacity { get; set; }
        #endregion

        #region method
        internal virtual void Start(int oriant, int[] pasenger, params int[] speed)
        {

        }
        #endregion

        internal virtual double calculate(ref int num1, int num2)
        {
            return num1 + num2;
        }
    }
}