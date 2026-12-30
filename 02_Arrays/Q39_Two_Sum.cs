// Q39 - Two Sum (Return Indices)
// Input: n, n array integers, then target.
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
        int target = int.Parse(input[inputIndex++]);
        Dictionary<int, int> seen = new Dictionary<int, int>();

        for (int i = 0; i < n; i++)
        {
            long requiredValue = (long)target - numbers[i];

            if (requiredValue >= int.MinValue &&
                requiredValue <= int.MaxValue &&
                seen.ContainsKey((int)requiredValue))
            {
                int firstIndex = seen[(int)requiredValue];
                Console.WriteLine(firstIndex + " " + i);
                return;
            }

            // Keep the first index for each value.
            if (!seen.ContainsKey(numbers[i]))
                seen.Add(numbers[i], i);
        }

        // The blackbook guarantees one solution; this is a safe fallback.
        Console.WriteLine("-1 -1");

        // Time: O(n) average. Extra space: O(n).
    }
}
