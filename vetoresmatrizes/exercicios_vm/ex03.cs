using System;

namespace AtividadeVetoresMatrizes.Exercicios
{
    public class Ex03
    {
        public static void Executar()
        {
            int[,] m = new int[3, 5];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write($"[{i},{j}]: ");
                    m[i, j] = int.Parse(Console.ReadLine());
                }
            }

            for (int i = 0; i < 3; i++)
            {
                int soma = 0;
                for (int j = 0; j < 5; j++)
                {
                    soma += m[i, j];
                }
                Console.WriteLine($"Soma linha {i}: {soma}");
            }
        }
    }
}