// Q26 - Maximum Consecutive Ones
// Input: n, followed by n binary values (0 or 1).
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
        int currentCount = 0;
        int maximumCount = 0;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == 1)
            {
                currentCount++;
                if (currentCount > maximumCount)
                    maximumCount = currentCount;
            }
            else
            {
                currentCount = 0;
            }
        }

        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(maximumCount);
    }
}
