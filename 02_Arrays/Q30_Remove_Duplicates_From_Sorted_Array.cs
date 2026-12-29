// Q30 - Remove Duplicates from a Sorted Array
// Input: n, followed by n integers in non-decreasing order.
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

        if (n == 0)
        {
            Console.WriteLine(0);
            return;
        }

        int uniqueCount = 1;

        for (int i = 1; i < n; i++)
        {
            if (numbers[i] != numbers[uniqueCount - 1])
            {
                numbers[uniqueCount] = numbers[i];
                uniqueCount++;
            }
        }

        // The first uniqueCount positions now contain the unique values.
        // The problem asks for the count, so only the count is printed.
        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(uniqueCount);
    }
}
