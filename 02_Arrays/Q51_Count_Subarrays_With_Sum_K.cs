// Q51 - Count Subarrays with Sum K
// Input: n, n array integers, then k.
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
