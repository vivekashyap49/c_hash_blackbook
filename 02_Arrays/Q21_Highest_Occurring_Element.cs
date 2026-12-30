// Q21 - Highest Occurring Element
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
        Dictionary<int, int> frequency = new Dictionary<int, int>();

        for (int i = 0; i < n; i++)
        {
            if (frequency.ContainsKey(numbers[i]))
                frequency[numbers[i]]++;
            else
                frequency.Add(numbers[i], 1);
        }

        int answer = -1;
        int highestFrequency = 0;

        foreach (KeyValuePair<int, int> item in frequency)
        {
            // If frequencies tie, choose the smaller number.
            if (item.Value > highestFrequency ||
                (item.Value == highestFrequency && item.Key < answer))
            {
                highestFrequency = item.Value;
                answer = item.Key;
            }
        }

        // Time: O(n) average. Extra space: O(n).
        Console.WriteLine(answer);
    }
}
