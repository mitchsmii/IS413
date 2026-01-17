using System.Diagnostics.Metrics;

namespace DiceRoll;
using DiceRoll;

public class Roll
{
    public static int[] RollDice(int n)
    {
        Random random = new Random();
        int[] counts = new int [11];
        
        System.Console.WriteLine("Your # of rolls: " + n);
        for (int i = 0; i < n; i++)
        {
            int dice1 = random.Next(1, 7);
            int dice2 = random.Next(1, 7);

            int sum = dice1 + dice2;
            counts[sum - 2]++;
        }
        return counts;
    }
}