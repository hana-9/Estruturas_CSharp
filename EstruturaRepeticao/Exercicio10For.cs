using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio10For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 10 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");
            Console.WriteLine("Programa Fatorial de Um Número");
            Console.WriteLine("");
            Console.WriteLine("Digite um número inteiro positivo:");
            int numero = Convert.ToInt32(Console.ReadLine());
   
            int fatorial = 1;

            for(int contador = 1; contador <= numero; contador++)
            {
                 fatorial = fatorial * contador;
              
            }
            Console.WriteLine("");
            Console.WriteLine($"O fatorial do número {numero} é {fatorial}");


        }
    }
}
