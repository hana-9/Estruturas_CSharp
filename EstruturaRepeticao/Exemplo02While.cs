using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exemplo02While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo de Repetição While");
            int contadora = 0;
            while (contadora < 11)
            {
                Console.WriteLine(contadora);
                contadora = contadora + 1;
            }
        }
    }
}
