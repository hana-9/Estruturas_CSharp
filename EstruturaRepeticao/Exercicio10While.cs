using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio10While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Solicitar 5 Números e Somá-los");
            Console.WriteLine("---------------------------------------");
            int contador = 0;
            int soma = 0;

            while (contador < 6)
            {

                Console.WriteLine("Digite um número: ");
                int numeroLido = Convert.ToInt16(Console.ReadLine());
                soma = soma + numeroLido;
                contador = contador + 1;

            }
            Console.WriteLine($"A soma dos cinco números digitados é {soma}");

       


        }
    }
}
