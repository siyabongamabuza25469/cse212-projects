using System;
using System.Collections.Generic;
using System.Linq;

public static class Divisors
{
    /// <summary>
    /// Entry point for the Divisors class.
    /// Runs test examples.
    /// </summary>
    public static void Run()
    {
        List<int> list = FindDivisors(80);
        Console.WriteLine("<List>{" + string.Join(", ", list) + "}"); 
        // Expected output: <List>{1, 2, 4, 5, 8, 10, 16, 20, 40}

        List<int> list1 = FindDivisors(79);
        Console.WriteLine("<List>{" + string.Join(", ", list1) + "}");
        // Expected output: <List>{1}
    }

    /// <summary>
    /// Finds all divisors of the number excluding the number itself.
    /// Includes 1 by definition.
    /// Uses an efficient approach checking divisors up to sqrt(number).
    /// </summary>
    /// <param name="number">The number to find divisors for</param>
    /// <returns>List of divisors in ascending order</returns>
    private static List<int> FindDivisors(int number)
    {
        if (number <= 1) 
            return new List<int>();

        var divisors = new SortedSet<int> { 1 }; // 1 is always a divisor for positive integers > 1

        int limit = (int)Math.Sqrt(number);

        for (int i = 2; i <= limit; i++)
        {
            if (number % i == 0)
            {
                divisors.Add(i);
                int pairedDivisor = number / i;
                if (pairedDivisor != number)
                {
                    divisors.Add(pairedDivisor);
                }
            }
        }

        return divisors.ToList();
    }
}