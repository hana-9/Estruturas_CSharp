using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio01DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 01 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int contador = 1;
            do
            {
                Console.WriteLine(contador);
                contador++;
            }
            while (contador < 16);
        }
    }
}
