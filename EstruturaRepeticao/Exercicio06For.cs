using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio06For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 06 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");

            Console.WriteLine("Programa Tabuada!");
            Console.WriteLine("Digite um número para mostrar sua tabuada:");
            int numero = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("");

            for( int contadora = 1; contadora < 11; contadora++)
            {
                int multiplicacao = numero * contadora;
                Console.WriteLine($"{numero} X {contadora} = {multiplicacao}");
            }

        }
    }
}
