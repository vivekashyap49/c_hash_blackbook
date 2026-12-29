// Q22 - Second Highest Occurring Element
// Input: n, followed by n integers.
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
