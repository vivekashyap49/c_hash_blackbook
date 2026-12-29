// Q32 - Union of Two Sorted Arrays
// Input: n1, n1 sorted integers, n2, then n2 sorted integers.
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
        int n1 = ReadInt();
        if (n1 < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] first = ReadArray(n1);
        int n2 = ReadInt();
        if (n2 < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] second = ReadArray(n2);
        List<int> union = new List<int>();
        int i = 0;
        int j = 0;

        while (i < n1 || j < n2)
        {
            int nextValue;

            if (j >= n2 || (i < n1 && first[i] < second[j]))
            {
                nextValue = first[i];
                i++;
            }
            else if (i >= n1 || second[j] < first[i])
            {
                nextValue = second[j];
                j++;
            }
            else
            {
                // Equal values occur in both arrays; add the value only once.
                nextValue = first[i];
                i++;
                j++;
            }

            if (union.Count == 0 || union[union.Count - 1] != nextValue)
                union.Add(nextValue);
        }

        // Time: O(n1 + n2). Extra space: O(n1 + n2) for the result.
        Console.WriteLine(string.Join(" ", union));
    }
}
