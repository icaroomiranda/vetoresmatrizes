using System;

namespace AtividadeVetoresMatrizes.Exercicios
{
    public class Ex02
    {
        public static void Executar()
        {
            string[] nomes = new string[10];
            double[] precos = new double[10];

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Nome: ");
                nomes[i] = Console.ReadLine();

                Console.Write("Preço: ");
                precos[i] = double.Parse(Console.ReadLine());
            }

            Console.Write("Digite o valor máximo: ");
            double valor = double.Parse(Console.ReadLine());

            Console.WriteLine("Produtos encontrados:");
            for (int i = 0; i < 10; i++)
            {
                if (precos[i] <= valor)
                {
                    Console.WriteLine($"{nomes[i]} - {precos[i]}");
                }
            }
        }
    }
}