using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio04While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Decrescente 20 até 1");
            Console.WriteLine("-----------------------------");
            int contadora = 20;
            while(contadora > 0)
            {
                Console.WriteLine("Número:" + contadora);
                contadora = contadora - 1;
            }
        }
    }
}
