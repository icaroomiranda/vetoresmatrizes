using System;

namespace AtividadeVetoresMatrizes.Exercicios
{
    public class Ex04
    {
        public static void Executar()
        {
            int[,] m = new int[5, 5];
            int valor = 1;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    m[i, j] = valor++;
                }
            }

            Console.WriteLine("Diagonal principal:");
            for (int i = 0; i < 5; i++)
                Console.WriteLine(m[i, i]);

            Console.WriteLine("Diagonal secundária:");
            for (int i = 0; i < 5; i++)
                Console.WriteLine(m[i, 4 - i]);
        }
    }
}