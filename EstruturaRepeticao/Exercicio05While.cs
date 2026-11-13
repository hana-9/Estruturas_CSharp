using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio05While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Números Ímpares de 1 até 25 ");
            Console.WriteLine("-----------------------------------");
            int contador = 1;

            while (contador < 26)
            {
                Console.WriteLine("Número: " + contador);
                contador = contador + 2;
            }
        }
    }
}
