using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_exc_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x, a, b;

            do
            {
                Console.Write("Digite um valor positivo: ");
                x = int.Parse(Console.ReadLine());
            }
            while (x <= 0);

            Console.Write("Digite o valor A: ");
            a = int.Parse(Console.ReadLine());

            Console.Write("Digite o valor B: ");
            b = int.Parse(Console.ReadLine());
            while (b <= a)
            {
                Console.Write("B deve ser maior que A. Digite novamente: ");
                b = int.Parse(Console.ReadLine());
            }

            for (int i = b; i >= a; i--)
            {
                Console.WriteLine(x + " x " + i + " = " + (x * i));
            }
            Console.ReadKey();

        }
    }
}