using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_exc_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 1, b = 1, c;

            Console.Write(a + " " + b + " ");

            for (int i = 3; i <= 30; i++)
            {
                c = a + b;
                Console.Write(c + " ");

                a = b;
                b = c;
            }
        }
    }
}
