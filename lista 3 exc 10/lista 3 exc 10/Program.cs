using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_3_exc_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valor, maior = 0, soma = 0;
            double media;

            for (int i = 1; i <= 10; i++)
            {
                do
                {
                    Console.Write("Digite um valor positivo: ");
                    valor = int.Parse(Console.ReadLine());

                    if (valor <= 0)
                    {
                        Console.WriteLine("Erro! Digite apenas valores positivos.");
                    }
                }
                while (valor <= 0);

                soma += valor;

                if (valor > maior)
                {
                    maior = valor;
                }
            }

            media = soma / 10.0;

            Console.WriteLine("Maior valor: " + maior);
            Console.WriteLine("Soma dos valores: " + soma);
            Console.WriteLine("Média: " + media);
        }
}   }

           
