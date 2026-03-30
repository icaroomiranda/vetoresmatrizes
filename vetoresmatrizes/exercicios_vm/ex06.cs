using System;

namespace AtividadeVetoresMatrizes.Exercicios
{
    public class Ex06
    {
        public static void Executar()
        {
            char[,] jogo = new char[3, 3];
            int jogada = 0;

            while (jogada < 9)
            {
                Console.Clear();

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write(jogo[i, j] == '\0' ? "-" : jogo[i, j]);
                    }
                    Console.WriteLine();
                }

                char jogador = (jogada % 2 == 0) ? 'X' : 'O';

                Console.WriteLine($"Jogador {jogador}");
                Console.Write("Linha: ");
                int l = int.Parse(Console.ReadLine());

                Console.Write("Coluna: ");
                int c = int.Parse(Console.ReadLine());

                if (jogo[l, c] == '\0')
                {
                    jogo[l, c] = jogador;
                    jogada++;
                }
            }
        }
    }
}