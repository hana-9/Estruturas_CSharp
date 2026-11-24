using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio08DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 08 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int resposta;
            do
            {
              
                Console.WriteLine("Faça sua Escolha!");
                Console.WriteLine("1 - Olá Mundo!");
                Console.WriteLine("2 - Bem-vindo(a)!");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("");
                resposta = Convert.ToInt16(Console.ReadLine());
                Console.WriteLine("");

                switch (resposta)
                {
                    case 1:
                        Console.WriteLine("Olá Mundo!");
                        Console.WriteLine("");
                        break;

                    case 2:
                        Console.WriteLine("Bem-vindo(a)!");
                        Console.WriteLine("");
                        break;

                    default:
                        Console.WriteLine("Resposta Inválida!");
                        Console.WriteLine("");
                        break;
                      
                }


            }
            while (resposta != 0);
            Console.WriteLine("");
            Console.WriteLine("Você saiu do programa!");

        }
    }
}
