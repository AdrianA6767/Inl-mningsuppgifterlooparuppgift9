using System;


namespace Inlämningsuppgifterlooparuppgift9
{
    class Program
    {
        static void Main(string[] args)
        {
            int rader = 4;

            for (int i = 1; i <= rader; i++)
            {
                for (int j = 1; j <= i; j++) 
                {
                    Console.Write("*");
                }
                Console.WriteLine(); 
            }


        }
    }
}
