using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio06While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Números Ímpares de 50 até 0 ");
            Console.WriteLine("-----------------------------------");
            int contadora = 50;
            while (contadora > -1)
            {
                Console.WriteLine("Número: " + contadora);
                contadora = contadora - 5;
            }
        }
    }
}
