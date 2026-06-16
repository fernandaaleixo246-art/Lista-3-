using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_exc_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string sexo;

            do
            {
                Console.Write("Digite o sexo (F/M): ");
                sexo = Console.ReadLine().ToUpper();
            }
            while (sexo != "F" && sexo != "M");

            Console.WriteLine("Sexo válido: " + sexo);
        }
    }
}
