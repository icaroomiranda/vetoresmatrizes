using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadeVetoresMatrizes.Exercicios
{
    public class Ex01
    {
        public static void Executar()
        {
            int[] v = new int[15];

            for (int i = 0; i < 15; i++)
            {
                Console.Write($"Digite o número {i}: ");
                v[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Posições pares:");
            for (int i = 0; i < 15; i += 2)
            {
                Console.WriteLine(v[i]);
            }
        }
    }
}