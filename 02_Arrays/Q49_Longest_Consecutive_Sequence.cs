// Q49 - Longest Consecutive Sequence
// Input: n, followed by n integers.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int n = int.Parse(input[inputIndex++]);
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        HashSet<int> values = new HashSet<int>();

        for (int i = 0; i < n; i++)
            values.Add(numbers[i]);

        int longestLength = 0;

        foreach (int value in values)
        {
            // A sequence starts when the previous integer is not present.
            if (value != int.MinValue && values.Contains(value - 1))
                continue;

            int currentValue = value;
            int currentLength = 1;

            while (currentValue != int.MaxValue &&
                   values.Contains(currentValue + 1))
            {
                currentValue++;
                currentLength++;
            }

            if (currentLength > longestLength)
                longestLength = currentLength;
        }

        // Time: O(n) average. Extra space: O(n).
        Console.WriteLine(longestLength);
    }
}
