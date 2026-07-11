using System;
using System.Collections.Generic;

public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // Plan:
        // 1. Create a new array of doubles with size `length`.
        // 2. Use a for loop to iterate from 0 to length-1.
        // 3. For each index i, calculate the multiple as number * (i + 1).
        //    - We use (i + 1) because the first multiple is number itself (1 * number).
        // 4. Assign this value to the i-th position in the array.
        // 5. After the loop end, return the filled array.

        double[] multiples = new double[length]; // Step 1

        for (int i = 0; i < length; i++) // Step 2
        {
            multiples[i] = number * (i + 1); // Step 3 and 4
        }

        return multiples; // Step 5
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // Plan:
        // 1. Find the split index where rotation happens. Since we are rotating right by 'amount', 
        //    the list segment to move to front is the last 'amount' elements.
        // 2. Use GetRange to get the last 'amount' elements from the list.
        // 3. Remove those last 'amount' elements from the original list.
        // 4. Insert the saved elements at the beginning of the list using InsertRange.
        // 5. The list is now rotated right by 'amount'.

        // Step 1: Calculate start index for the slice to move
        int startIndex = data.Count - amount;

        // Step 2: Get the last 'amount' elements
        List<int> tailSegment = data.GetRange(startIndex, amount);

        // Step 3: Remove the last 'amount' elements from original list
        data.RemoveRange(startIndex, amount);

        // Step 4: Insert the saved elements at the beginning of the list
        data.InsertRange(0, tailSegment);

        // Step 5 done: list modified in-place
    }
}