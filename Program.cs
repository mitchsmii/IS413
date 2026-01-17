using DiceRoll;

internal class Program
{
    public static void Main(string[] args)
    {
        Console.Write("How many times would you like to roll?: ");
        int numRolls = Convert.ToInt32(Console.ReadLine());

        int[] counts = Roll.RollDice(numRolls);
        Histogram(counts, numRolls);
    }

    public static void Histogram(int[] counts, int totalRolls)
    {
        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {totalRolls}.");
        Console.WriteLine();

        for (int i = 0; i < counts.Length; i++)
        {
            int sum = i + 2; // 0->2, 1->3, ... 10->12
            double pct = (double)counts[i] / totalRolls * 100;
            int stars = (int)Math.Round(pct);

            Console.Write($"{sum}: ");
            Console.WriteLine(new string('*', stars));
        }
    }
}