using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio09DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 09 do Laço Do While");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Digite Números e Lhe Direi a Quantidade Desejada!");
            int resposta, quantidade = 0;

            do
            {
          
                Console.WriteLine("");
                Console.WriteLine("Digite um número:");
                Console.WriteLine("Ou digite 0 para sair...");
                resposta = Convert.ToInt16(Console.ReadLine());
                Console.WriteLine("");
                quantidade = quantidade + 1;

                if (resposta == 0)
                {
                    quantidade = quantidade - 1;
                }
            }
            while (resposta != 0);
            Console.WriteLine("");
            Console.WriteLine($"A quantidade de números digitados é: {quantidade}");

        }
    }
}
