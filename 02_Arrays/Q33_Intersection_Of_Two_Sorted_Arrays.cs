// Q33 - Intersection of Two Sorted Arrays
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
        List<int> intersection = new List<int>();
        int i = 0;
        int j = 0;

        while (i < n1 && j < n2)
        {
            if (first[i] == second[j])
            {
                intersection.Add(first[i]);
                i++;
                j++;
            }
            else if (first[i] < second[j])
            {
                i++;
            }
            else
            {
                j++;
            }
        }

        // Advancing both pointers on equality preserves common duplicate counts.
        // Time: O(n1 + n2). Extra space: O(min(n1, n2)) for the result.
        Console.WriteLine(string.Join(" ", intersection));
    }
}
