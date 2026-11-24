using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio07DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 07 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int resposta;
            do
            {
                Console.WriteLine("Digite uma idade:");
                resposta = Convert.ToInt16(Console.ReadLine());
                Console.WriteLine("");

            }
            while (resposta < 0);
            Console.WriteLine("");
            Console.WriteLine($"A idade digitada é {resposta}");
            

        }
    }
}
