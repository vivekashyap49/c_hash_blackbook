// Q46 - Find the Repeating and Missing Number
// Input: n, followed by n integers in the range 1 to n.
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
        int[] frequency = new int[n + 1];
        bool validInput = true;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] < 1 || numbers[i] > n)
            {
                validInput = false;
                break;
            }

            frequency[numbers[i]]++;
        }

        if (!validInput)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int repeating = -1;
        int missing = -1;

        for (int value = 1; value <= n; value++)
        {
            if (frequency[value] == 2)
                repeating = value;
            else if (frequency[value] == 0)
                missing = value;
        }

        // Required order: repeating number first, missing number second.
        // Time: O(n). Extra space: O(n).
        Console.WriteLine(repeating + " " + missing);
    }
}
