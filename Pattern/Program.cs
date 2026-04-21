using System;

namespace PatternApp
{
    class Program
    {
        static void Main(string[] args)
        {
            int rows = 6;
            int cols = 6;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= cols; j++)
                {
                    if (i == 1 || i == rows || i == j)
                    {
                        Console.Write("&");
                    }
                    else
                    {
                        Console.Write("*");
                    }

                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }
}