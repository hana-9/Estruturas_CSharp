using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio06DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 06 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int resposta;
            do
            {
                Console.WriteLine("Digite um número:");
                resposta = Convert.ToInt16(Console.ReadLine());
                Console.WriteLine("");
            }
            while (resposta < 0 || resposta > 10);
            Console.WriteLine("");
            Console.WriteLine("Você digitou um número válido!");
        }
    }
}
