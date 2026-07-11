using System;
using System.Collections.Generic;

public static class MultiplesOfSolution
{
public static List<int> MultiplesOf(int number, int maxLimit)
{
    var multiples = new List<int>();
    if (number == 0 || maxLimit <= 0)
        return multiples;

    int absNumber = Math.Abs(number);

    for (int i = 1; i * absNumber <= maxLimit; i++)
    {
        multiples.Add(i * absNumber);
    }

    return multiples;
}
}