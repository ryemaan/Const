using Constructor;
using System.ComponentModel.DataAnnotations;

Car class1 = new Car();
Car class2 = new Car();

Ram ram1 = new Ram();

int num1 = 5;
var ram2 = new Ram();
Console.WriteLine(ram2.calculate(ref num1, 6));