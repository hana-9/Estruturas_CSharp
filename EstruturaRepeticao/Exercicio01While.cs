using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio01While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Contagem");
            Console.WriteLine("------------");
            int contadora = 1;
            while (contadora < 16)
            {
                Console.WriteLine(contadora);
                contadora++;
            }
        }
    }
}
