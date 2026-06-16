using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_exc_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valor;

            do
            {
                Console.Write("Digite um valor positivo: ");
                valor = int.Parse(Console.ReadLine());
            }
            while (valor <= 0);

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{valor} x {i} = {valor * i}");
            }
        }
    }
}
