using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio07While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Números Positivo Até Ser Negativo ");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Digite um número positivo");
            int numeroLido = Convert.ToInt16(Console.ReadLine());
            while (numeroLido > -1)
            {
                Console.WriteLine("Digite um número");
                numeroLido = Convert.ToInt16(Console.ReadLine());

            }


        }
    }
}
