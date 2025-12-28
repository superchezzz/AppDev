using System;

public class WinrateCalculator
{
    public static void Main()
    {
        Console.Write("----Winrate Calculator----\nEnter your desired winrate: ");
        double desiredWinrate = double.Parse(Console.ReadLine());

        Console.Write("Enter your current winrate: ");
        double currentWinrate = double.Parse(Console.ReadLine());

        Console.Write("Enter your current number of matches: ");
        int numOfMatches = int.Parse(Console.ReadLine());

        double currentWins = (currentWinrate / 100) * numOfMatches;

        if (desiredWinrate <= currentWinrate)
        {
            Console.WriteLine("You have already achieved or surpassed this winrate!");
        }
        else if (desiredWinrate >= 100)
        {
            Console.WriteLine("A 100% winrate is mathematically impossible if you have already lost a game.");
        }
        else
        {
            double targetDecimal = desiredWinrate / 100;
            double winsNeeded = (targetDecimal * numOfMatches - currentWins) / (1 - targetDecimal);
            int finalResult = (int)Math.Ceiling(Math.Round(winsNeeded, 10));

            Console.WriteLine("\n--- Results ---");
            Console.WriteLine($"To reach {desiredWinrate}%, you need {finalResult} more wins in a row.");
        }
    }
}