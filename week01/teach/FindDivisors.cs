using System;
using System.Collections.Generic;

public static class Divisor
{
    public static List<int> FindDivisors(int number)
{
    var divisors = new SortedSet<int> { 1 };

    if (number <= 1)
        return new List<int>();

    int limit = (int)Math.Sqrt(number);

    for (int i = 2; i <= limit; i++)
    {
        if (number % i == 0)
        {
            divisors.Add(i);
            int paired = number / i;
            if (paired != number)
                divisors.Add(paired);
        }
    }

    return new List<int>(divisors);
}}