// Q48 - Merge Two Sorted Arrays Without Extra Space
// Input: m, n, m actual values of the first sorted array, then n values of the second sorted array.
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
        int m = ReadInt();
        int n = ReadInt();

        if (m < 0 || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Create m + n positions. The first m positions hold real values;
        // the remaining n positions are available for the merged values.
        int[] first = new int[m + n];

        for (int i = 0; i < m; i++)
            first[i] = ReadInt();

        int[] second = ReadArray(n);

        int firstIndex = m - 1;
        int secondIndex = n - 1;
        int writeIndex = m + n - 1;

        // Fill the first array from right to left.
        while (secondIndex >= 0)
        {
            if (firstIndex >= 0 && first[firstIndex] > second[secondIndex])
            {
                first[writeIndex] = first[firstIndex];
                firstIndex--;
            }
            else
            {
                first[writeIndex] = second[secondIndex];
                secondIndex--;
            }

            writeIndex--;
        }

        // The final sorted array is stored in first.
        // Time: O(m + n). Extra space: O(n) for the second input array.
        PrintArray(first);
    }
}
