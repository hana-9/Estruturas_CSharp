using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Menu
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Sessão de Menu do Projeto EstruturaRepeticao ");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Digite o Exemplo ou Exercício Desejado:");
            Console.WriteLine("1 - ExemploEstruturaWhile ");
            Console.WriteLine("2 - ExemploDoWhile ");
            Console.WriteLine("3 - Exemplo02While ");
            Console.WriteLine("4 - ExemploFor");
            Console.WriteLine("5 - Exercicio01While");
            Console.WriteLine("6 - Exercicio02While");
            Console.WriteLine("7 - Exercicio03While");
            Console.WriteLine("8 - Exercicio04While");
            Console.WriteLine("9 - Exercicio05While");
            Console.WriteLine("10 - Exercicio06While");
            Console.WriteLine("11 - Exercicio07While");
            Console.WriteLine("12 - Exercicio08While");
            Console.WriteLine("13 - Exercicio09While");
            Console.WriteLine("14 - Exercicio10While");
            Console.WriteLine("13 - Exercicio11While");
            Console.WriteLine("-----------------------------------");

            int escolha = Convert.ToInt16(Console.ReadLine());

            switch (escolha)
            {
                case 1:
                    Console.WriteLine("Você escolheu ExemploEstruturaWhile ");
                    ExemploEstruturaWhile.Main(args);
                    break;

                case 2:
                    Console.WriteLine(" Você escolheu ExemploDoWhile ");
                    ExemploDoWhile.Main(args);
                    break;

                case 3:
                    Console.WriteLine(" Você escolheu Exemplo02While ");
                    Exemplo02While.Main(args);
                    break;

                case 4:
                    Console.WriteLine(" Você escolheu ExemploFor ");
                    ExemploFor.Main(args);
                    break;

                case 5:
                    Console.WriteLine(" Você escolheu Exercicio01While ");
                    Exercicio01While.Main(args);
                    break;

                case 6:
                    Console.WriteLine(" Você escolheu Exercicio02While ");
                    Exercicio02While.Main(args);
                    break;

                case 7:
                    Console.WriteLine(" Você escolheu Exercicio03While ");
                    Exercicio03While.Main(args);
                    break;

                case 8:
                    Console.WriteLine(" Você escolheu Exercicio04While ");
                    Exercicio04While.Main(args);
                    break;

                case 9:
                    Console.WriteLine(" Você escolheu Exercicio05While ");
                    Exercicio05While.Main(args);
                    break;

                case 10:
                    Console.WriteLine(" Você escolheu Exercicio06While ");
                    Exercicio06While.Main(args);
                    break;

                case 11:
                    Console.WriteLine(" Você escolheu Exercicio07While ");
                    Exercicio07While.Main(args);
                    break;

                case 12:
                    Console.WriteLine(" Você escolheu Exercicio08While ");
                    Exercicio08While.Main(args);
                    break;

                case 13:
                    Console.WriteLine(" Você escolheu Exercicio09While ");
                    Exercicio09While.Main(args);
                    break;

                case 14:
                    Console.WriteLine(" Você escolheu Exercicio10While ");
                    Exercicio10While.Main(args);
                    break;


                default:
                    Console.WriteLine("Opção Inválida");
                    break;




            }

        }
    }
}
