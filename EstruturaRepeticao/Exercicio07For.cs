using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio07For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 07 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");
            int somadora = 0;
            for(int contador = 1; contador < 51; contador++)
            {
                 somadora = somadora + contador;
                Console.WriteLine(contador);
              
            }
            Console.WriteLine("");
            Console.WriteLine($"A soma dos números de 1 a 50 é {somadora}");
        }
    }
}
