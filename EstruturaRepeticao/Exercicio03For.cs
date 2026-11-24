using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio03For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 03 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");

            for( int contador = 2; contador < 51; contador = contador + 2)
            {
                Console.WriteLine(contador);
            }
        }
    }
}
