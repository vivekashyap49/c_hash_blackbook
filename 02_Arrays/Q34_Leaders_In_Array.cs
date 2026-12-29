// Q34 - Leaders in an Array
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
        List<int> leaders = new List<int>();

        if (n > 0)
        {
            int greatestOnRight = numbers[n - 1];
            leaders.Add(greatestOnRight);

            // The rightmost value is always a leader.
            for (int i = n - 2; i >= 0; i--)
            {
                if (numbers[i] > greatestOnRight)
                {
                    leaders.Add(numbers[i]);
                    greatestOnRight = numbers[i];
                }
            }
        }

        // We scanned from right to left, so restore the original order.
        leaders.Reverse();

        // A leader must be strictly greater than every value to its right.
        // Time: O(n). Extra space: O(n) for the result.
        Console.WriteLine(string.Join(" ", leaders));
    }
}
