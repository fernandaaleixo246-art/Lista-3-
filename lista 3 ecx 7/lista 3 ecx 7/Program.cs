using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_ecx_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int n = 1; n <= 20; n++)
            {
                Console.WriteLine($"\nTabuada do {n}");

                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{n} x {i} = {n * i}");
                }

                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}
