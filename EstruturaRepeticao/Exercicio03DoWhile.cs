using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio03DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 03 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int contador = 2;
            do
            {
                Console.WriteLine(contador);
                contador = contador + 2;
            }
            while (contador < 21);
        }
    }
}
