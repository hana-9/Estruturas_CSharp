using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstruturaRepeticao
{
    internal class Exercicio09For
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exercício 09 Laço de Repetição For");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("");
            Console.WriteLine("Programa Calcular Média de Notas");
            float totalNotas = 0;
            for (int contadora = 1; contadora < 6; contadora++)
            {
                Console.WriteLine("Digite a nota do aluno:");
                float nota = Convert.ToSingle(Console.ReadLine());
                Console.WriteLine("");
                totalNotas = totalNotas + nota;  
            }
            float media = (totalNotas) / 5;
            Console.WriteLine($"A média aritmética das notas é: {media}");

        }
    }
}
