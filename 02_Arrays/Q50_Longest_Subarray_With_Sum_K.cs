// Q50 - Longest Subarray with Sum K
// Input: n, n array integers, then k. Array values may be negative.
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
        int k = int.Parse(input[inputIndex++]);

        // Store the first index where each prefix sum appears.
        Dictionary<long, int> firstIndex = new Dictionary<long, int>();
        firstIndex.Add(0, -1);

        long prefixSum = 0;
        int longestLength = 0;

        for (int i = 0; i < n; i++)
        {
            prefixSum = prefixSum + numbers[i];
            long requiredPrefix = prefixSum - k;
            int startIndex;

            if (firstIndex.TryGetValue(requiredPrefix, out startIndex))
            {
                int currentLength = i - startIndex;
                if (currentLength > longestLength)
                    longestLength = currentLength;
            }

            // Keep the earliest index to make a matching subarray as long as possible.
            if (!firstIndex.ContainsKey(prefixSum))
                firstIndex.Add(prefixSum, i);
        }

        // This method works for both positive and negative array values.
        // Time: O(n) average. Extra space: O(n).
        Console.WriteLine(longestLength);
    }
}
