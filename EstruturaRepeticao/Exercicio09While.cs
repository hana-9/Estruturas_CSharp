using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio09While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Soma dos Números de 1 até 50");
            Console.WriteLine("-------------------------------------");
            int contadora = 1;
            int somadora = 0;

            while (contadora < 51)
            {
                somadora = somadora + contadora;
                Console.WriteLine("Valor da contadora: " + contadora);
                Console.WriteLine("A soma dos números: " + somadora);
                contadora++;
            }
        }
    }
}
