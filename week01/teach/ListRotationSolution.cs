using System;
using System.Collections.Generic;
using System.Linq;

public static class ListRotationSolution
{
    /// <summary>
    /// Rotates a list to the right by k positions.
    /// If k is greater than list size, rotation is modulo list size.
    /// </summary>
    public static List<T> RotateListRight<T>(List<T> list, int k)
{
    if (list == null || list.Count == 0)
        return new List<T>();

    int count = list.Count;
    k = ((k % count) + count) % count;  // Normalize negative k

    if (k == 0)
        return new List<T>(list);

    var rotated = new List<T>(count);
    rotated.AddRange(list.Skip(count - k));
    rotated.AddRange(list.Take(count - k));

    return rotated;
}
}
