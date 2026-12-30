// Q22 - Second Highest Occurring Element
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

        int highestFrequency = 0;
        foreach (KeyValuePair<int, int> item in frequency)
        {
            if (item.Value > highestFrequency)
                highestFrequency = item.Value;
        }

        // Find the next lower frequency level (not a tie at the top level).
        int secondFrequency = 0;
        foreach (KeyValuePair<int, int> item in frequency)
        {
            if (item.Value < highestFrequency && item.Value > secondFrequency)
                secondFrequency = item.Value;
        }

        int answer = -1;
        bool found = false;

        foreach (KeyValuePair<int, int> item in frequency)
        {
            if (secondFrequency > 0 && item.Value == secondFrequency)
            {
                if (!found || item.Key < answer)
                {
                    answer = item.Key;
                    found = true;
                }
            }
        }

        // The blackbook example [4,4,5,5,6,7] therefore returns 6.
        // Time: O(n) average. Extra space: O(n).
        Console.WriteLine(answer);
    }
}
