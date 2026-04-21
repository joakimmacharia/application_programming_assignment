using System;

class ComputerGame
{
    static void Main(string[] args)
    {
        int secretNumber = 7;
        int totalScore = 0;

        Console.Write("Enter the number of rounds you wish to play: ");
        int rounds = int.Parse(Console.ReadLine());

        for (int i = 1; i <= rounds; i++)
        {
            Console.Write($"Round {i} - Enter your lucky number: ");
            int luckyNumber = int.Parse(Console.ReadLine());
            int remainder = luckyNumber % secretNumber;

            if (remainder == 0)
            {
                Console.WriteLine("It's a DRAW! Score +1");
                totalScore += 1;
            }
            else if (remainder % 2 == 0)
            {
                Console.WriteLine("You WIN this round! Score +3");
                totalScore += 3;
            }
            else
            {
                Console.WriteLine("You LOSE this round! Score -3");
                totalScore -= 3;
            }
            Console.WriteLine($"Current Total Score: {totalScore}");
        }

        Console.WriteLine("\n=== GAME OVER ===");
        Console.WriteLine($"Final Score: {totalScore}");
        if (totalScore > 0)
            Console.WriteLine("Congratulations! You WIN the game!");
        else
            Console.WriteLine("Sorry! You LOST the game.");
    }
}
