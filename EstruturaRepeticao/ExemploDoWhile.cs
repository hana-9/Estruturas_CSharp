using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class ExemploDoWhile
    {
        public static void Main(string[] args)
        {
            int contadora = 0;
            Console.WriteLine("Exemplo de Repetição Do While");

            do
            {
                Console.WriteLine(contadora);
                contadora++;
            }
            while (contadora < 11);
        }
    }
}
