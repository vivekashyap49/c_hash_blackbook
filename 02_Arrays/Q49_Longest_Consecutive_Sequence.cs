// Q49 - Longest Consecutive Sequence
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
