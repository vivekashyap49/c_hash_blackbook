// Q50 - Longest Subarray with Sum K
// Input: n, n array integers, then k. Array values may be negative.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

class Program
{
    // Reads integers separated by spaces or new lines.
    static string[] inputTokens = new string[0];
    static int tokenIndex = 0;

    static int ReadInt()
    {
        while (tokenIndex >= inputTokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                throw new InvalidOperationException("Not enough input was provided.");

            inputTokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        int value = int.Parse(inputTokens[tokenIndex]);
        tokenIndex++;
        return value;
    }

    static int[] ReadArray(int size)
    {
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = ReadInt();
        return array;
    }

    static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(" ", array));
    }

    static void Main()
    {
        int n = ReadInt();
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = ReadArray(n);
        int k = ReadInt();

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
