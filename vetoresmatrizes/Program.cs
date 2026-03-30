using System;
using AtividadeVetoresMatrizes.Exercicios;

class Program
{
    static void Main()
    {
        int op;

        do
        {
            Console.WriteLine("\n= MENU =");
            Console.WriteLine("1 - Vetor posições pares");
            Console.WriteLine("2 - Produtos por preço");
            Console.WriteLine("3 - Soma das linhas (matriz)");
            Console.WriteLine("4 - Diagonais da matriz");
            Console.WriteLine("5 - Alunos e médias");
            Console.WriteLine("6 - Jogo da Velha");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Ex01.Executar(); break;
                case 2: Ex02.Executar(); break;
                case 3: Ex03.Executar(); break;
                case 4: Ex04.Executar(); break;
                case 5: Ex05.Executar(); break;
                case 6: Ex06.Executar(); break;
            }

        } while (op != 0);
    }
}