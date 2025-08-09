using System;
using System.ComponentModel.Design;
using System.Runtime.Intrinsics.X86;

class Adivinhar
{
    static void Main()
    {
        bool repetir = true;
        while (repetir)
        {
            int n1;
            int n2;


            Random random = new();
            int numeroAleatorio = random.Next(1, 10000);
            n1 = numeroAleatorio;
            Console.WriteLine("Escolhi um numero de 0 a 1000, tente adivinhar");
            do
            {
                n2 = int.Parse(Console.ReadLine());


                if (n2 > n1)

                {
                    Console.WriteLine("O numero que escolhi foi menor");
                }
                else if (n2 < n1)
                {
                    Console.WriteLine("O nuemro escolhido foi maior");

                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Voce acertou o numero é {n1}");
                    Console.ResetColor();
                }
            } while (n2 != n1);
            Console.WriteLine("Deseja jogar dnv?(s/n)");
            string resposta = Console.ReadLine().ToLower();
            if (resposta == "s")
            {
                repetir = true;

            }
            else { repetir = false; }

        }
    }
}