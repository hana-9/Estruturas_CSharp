using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio10DoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 10 do Laço Do While");
            Console.WriteLine("-----------------------------");
            int senha;
            Console.WriteLine("---Tente Adivinhar a Senha!---");
            Console.WriteLine("");

            do
            {
                Console.WriteLine("Digite a senha de 4 digitos: ");
                senha = Convert.ToInt16(Console.ReadLine());
                Console.WriteLine("");

            }
            while (senha != 2501);
            Console.WriteLine("");
            Console.WriteLine("Você acertou a senha!!");
        }
    }
}
