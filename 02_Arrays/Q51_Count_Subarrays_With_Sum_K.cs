// Q51 - Count Subarrays with Sum K
// Input: n, n array integers, then k.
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

        // frequency[prefix] stores how many times a prefix sum has appeared.
        Dictionary<long, long> frequency = new Dictionary<long, long>();
        frequency.Add(0, 1);

        long prefixSum = 0;
        long subarrayCount = 0;

        for (int i = 0; i < n; i++)
        {
            prefixSum = prefixSum + numbers[i];
            long requiredPrefix = prefixSum - k;
            long previousCount;

            if (frequency.TryGetValue(requiredPrefix, out previousCount))
                subarrayCount = subarrayCount + previousCount;

            if (frequency.ContainsKey(prefixSum))
                frequency[prefixSum]++;
            else
                frequency.Add(prefixSum, 1);
        }

        // Time: O(n) average. Extra space: O(n).
        Console.WriteLine(subarrayCount);
    }
}
