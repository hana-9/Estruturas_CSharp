using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio03While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Decremento");
            int contagem = 10;
            while(contagem > -1)
            {
                Console.WriteLine(contagem);
                contagem--;
            }
        }
    }
}
