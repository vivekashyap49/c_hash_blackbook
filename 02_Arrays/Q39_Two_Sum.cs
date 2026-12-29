// Q39 - Two Sum (Return Indices)
// Input: n, n array integers, then target.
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
        int target = ReadInt();
        Dictionary<int, int> seen = new Dictionary<int, int>();

        for (int i = 0; i < n; i++)
        {
            long requiredValue = (long)target - numbers[i];

            if (requiredValue >= int.MinValue &&
                requiredValue <= int.MaxValue &&
                seen.ContainsKey((int)requiredValue))
            {
                int firstIndex = seen[(int)requiredValue];
                Console.WriteLine(firstIndex + " " + i);
                return;
            }

            // Keep the first index for each value.
            if (!seen.ContainsKey(numbers[i]))
                seen.Add(numbers[i], i);
        }

        // The blackbook guarantees one solution; this is a safe fallback.
        Console.WriteLine("-1 -1");

        // Time: O(n) average. Extra space: O(n).
    }
}
