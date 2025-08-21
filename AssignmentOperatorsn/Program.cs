using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOperatorsn
{
    /*
     * Assignment operator is used to assign values.
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a value");
            int a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("value of a is " + a);
            int b = a;
            Console.WriteLine("value of b is " + b);
            //a = a + 100;
            a += 100;
            Console.WriteLine("a value is "+a);
            a -= 100;
            Console.WriteLine("value of a is" + a);
            a *= 100;
            Console.WriteLine("value of a is " + a);
            a /= 100;
            Console.WriteLine("value of a is " + a);
            a%=100;
            Console.WriteLine("value of a is " + a);

            
        }
    }
}
