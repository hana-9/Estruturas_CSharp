using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class ExemploForeach
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo do Laço de Repetição Foreach");

            string[] carros = { "Corola", "Impala", "Mustang" };

            foreach(string elemento in carros)
            {
                Console.WriteLine("Carro: "+ elemento);
            }
        }
    }
}
