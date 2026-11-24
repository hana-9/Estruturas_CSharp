using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio05DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 05 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int contador = 0;

            do
            {
                Console.WriteLine(contador);
                contador = contador + 5;
            }
            while (contador < 51);
        }
    }
}
