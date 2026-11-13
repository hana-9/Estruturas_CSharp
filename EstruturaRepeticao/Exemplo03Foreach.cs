using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exemplo03Foreach
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo 03 Laço de Repetição Foreach");

            int[] numeroCasa = { 221, 1408, 2266 };
            foreach(int casa in numeroCasa)
            {
                Console.WriteLine("Número da Casa: " + casa);
            }
        }
    }
}
