using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LISTA_3_ATV_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N;

            do
            {
                Console.Write("Digite N (maior que 0 e menor que 20): ");
                N = Convert.ToInt32(Console.ReadLine());

                if (N <= 0 || N >= 20)
                    Console.WriteLine("Valor inválido!");
            }
            while (N <= 0 || N >= 20);

            double valor, soma = 0, maior = 0, menor = 0;
            int positivos = 0, negativos = 0;

            for (int i = 1; i <= N; i++)
            {
                Console.Write($"Digite o {i}º valor: ");
                valor = Convert.ToDouble(Console.ReadLine());

                if (i == 1)
                {
                    maior = valor;
                    menor = valor;
                }

                if (valor > maior) maior = valor;
                if (valor < menor) menor = valor;

                soma += valor;

                if (valor > 0)
                    positivos++;
                else if (valor < 0)
                    negativos++;
            }

            Console.WriteLine("\nMaior valor: " + maior);
            Console.WriteLine("Menor valor: " + menor);
            Console.WriteLine("Soma: " + soma);
            Console.WriteLine("Média: " + (soma / N));
            Console.WriteLine("Percentual positivos: " + (positivos * 100.0 / N) + "%");
            Console.WriteLine("Percentual negativos: " + (negativos * 100.0 / N) + "%");
        }
    }
}
