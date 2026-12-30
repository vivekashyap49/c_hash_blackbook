// Q34 - Leaders in an Array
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
        List<int> leaders = new List<int>();

        if (n > 0)
        {
            int greatestOnRight = numbers[n - 1];
            leaders.Add(greatestOnRight);

            // The rightmost value is always a leader.
            for (int i = n - 2; i >= 0; i--)
            {
                if (numbers[i] > greatestOnRight)
                {
                    leaders.Add(numbers[i]);
                    greatestOnRight = numbers[i];
                }
            }
        }

        // We scanned from right to left, so restore the original order.
        leaders.Reverse();

        // A leader must be strictly greater than every value to its right.
        // Time: O(n). Extra space: O(n) for the result.
        Console.WriteLine(string.Join(" ", leaders));
    }
}
