using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio08While
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Tabuada ");
            Console.WriteLine("-----------------");
            Console.WriteLine("Digite um número para mostrar sua tabuada");
            int numero = Convert.ToInt16(Console.ReadLine());
            int contadora = 1;
            

            while(contadora < 11)
            {
                int tabuada = numero * contadora;
                Console.WriteLine(numero + "X" + contadora + " = "+ tabuada);
                contadora++;
            }
        }
    }
}
