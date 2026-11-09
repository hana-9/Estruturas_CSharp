using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaSwitchCase
{
    internal class Exercicio03SwitchCase
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Cardápio");
            Console.WriteLine("-------------");
            Console.WriteLine("Digite um número do seu pedido:");
            Console.WriteLine("1- Hambúrguer");
            Console.WriteLine("2- Pizza");
            Console.WriteLine("3- Refrigerante");
            Console.WriteLine("4- Suco");
            Console.WriteLine("5- Bolo");
            Console.WriteLine("-------------");
            int pedido = Convert.ToInt16(Console.ReadLine());
            switch (pedido)
            {
                case 1:
                    Console.WriteLine("Seu pedido é Hambúrguer. Preço: R$ 15,00");
                    break;
                case 2:
                    Console.WriteLine("Seu pedido é Pizza. Preço: R$ 20,00");
                    break;
                case 3:
                    Console.WriteLine("Seu pedido é Refigerante. Preço: R$ 9,00");
                    break;
                case 4:
                    Console.WriteLine("Seu pedido é Suco. Preço: R$ 7,00");
                    break;
                case 5:
                    Console.WriteLine("Seu pedido é Bolo. Preço: R$ 12,00");
                    break;
                default:
                    Console.WriteLine("Pedido Inválido");
                    break;
            }
        }
    }
}
