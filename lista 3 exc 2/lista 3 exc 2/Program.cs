using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_exc_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;

            Console.Write("Digite o primeiro valor: ");
            a = int.Parse(Console.ReadLine());

            Console.Write("Digite o segundo valor: ");
            b = int.Parse(Console.ReadLine());

            while (b <= a)
            {
                Console.Write("O segundo valor deve ser maior. Digite novamente: ");
                b = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Valores válidos!");
        }
    }
}
