using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio04DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 04 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int contadora = 1;

            do
            {
                Console.WriteLine(contadora);
                contadora = contadora + 2;

            }
            while (contadora < 20);



        }
    }
}
