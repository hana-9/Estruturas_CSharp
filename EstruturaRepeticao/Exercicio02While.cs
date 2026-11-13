using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio02While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Números Pares de 2 até 30 ");
            Console.WriteLine("-----------------------------");
            int contadora = 2;

            while(contadora < 31)
            {
                Console.WriteLine("Número: " + contadora);
                contadora = contadora + 2;
            }

        }
    }
}
