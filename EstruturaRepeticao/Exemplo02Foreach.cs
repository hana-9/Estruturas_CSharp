using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exemplo02Foreach
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo de Laço de Repetição Foreach");

            int[] idade = { 19, 20, 25 };

            foreach(int elementos in idade)
            {
                Console.WriteLine("idade: "+ elementos);
            }
        }
    }
}
