using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio02DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 02 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int contadora = 20;
            do
            {
                Console.WriteLine(contadora);
                contadora--;
            } 
            while (contadora > 9);

        }
    }
}
