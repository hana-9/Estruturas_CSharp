using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaSwitchCase
{
    internal class Exercicio01SwitchCase
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Períodos do Dia");
            Console.WriteLine("Digite um número correspondente ao período desejado:");
            Console.WriteLine("1: Manhã");
            Console.WriteLine("2: Tarde");
            Console.WriteLine("3: Noite");
            int numero = Convert.ToInt16(Console.ReadLine());
            switch (numero) {
                case 1:
                    Console.WriteLine("1: Manhã");
                    break;
                case 2:
                    Console.WriteLine("2: Tarde");
                    break;
                case 3:
                    Console.WriteLine("3: Noite");
                    break;
                default:
                    Console.WriteLine("Valor Inválido");
                    break;
            }





        }
    }
}
