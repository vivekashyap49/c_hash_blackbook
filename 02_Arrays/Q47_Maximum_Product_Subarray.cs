// Q47 - Maximum Product Subarray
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
        if (n <= 0) { Console.WriteLine(0); return; }

        int[] numbers = ReadArray(n);
        long maximumEndingHere = numbers[0];
        long minimumEndingHere = numbers[0];
        long answer = numbers[0];

        for (int i = 1; i < n; i++)
        {
            long value = numbers[i];

            // A negative number swaps the roles of maximum and minimum products.
            if (value < 0)
            {
                long temporary = maximumEndingHere;
                maximumEndingHere = minimumEndingHere;
                minimumEndingHere = temporary;
            }

            long productWithMaximum = maximumEndingHere * value;
            long productWithMinimum = minimumEndingHere * value;

            maximumEndingHere = Math.Max(value, productWithMaximum);
            minimumEndingHere = Math.Min(value, productWithMinimum);

            if (maximumEndingHere > answer)
                answer = maximumEndingHere;
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(answer);
    }
}
