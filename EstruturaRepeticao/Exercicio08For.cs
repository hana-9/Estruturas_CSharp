using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio08For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 08 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");

            int somador = 0;

            Console.WriteLine("Programa Somar 5 Números");

            Console.WriteLine("");

            for (int contadora = 0; contadora < 5; contadora++)
            {
              
                Console.WriteLine("Digite um número:");
                int numero = Convert.ToInt16(Console.ReadLine());
                somador = somador + numero;

            }

            Console.WriteLine("");
            Console.WriteLine($"A soma dos números digitados é: {somador}");
        }
    }
}
