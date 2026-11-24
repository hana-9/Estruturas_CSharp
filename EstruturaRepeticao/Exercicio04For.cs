using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio04For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 04 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");
            for( int contadora = 1; contadora < 30; contadora = contadora + 2)
            {
                Console.WriteLine(contadora);
            }
        }
    }
}
