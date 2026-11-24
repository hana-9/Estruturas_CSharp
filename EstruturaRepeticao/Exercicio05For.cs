using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio05For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 05 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");
            for( int contador = 10; contador < 101; contador = contador + 10)
            {
                Console.WriteLine(contador);
            }
        }
    }
}
