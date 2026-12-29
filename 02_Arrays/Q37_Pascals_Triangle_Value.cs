// Q37 - Find a Value in Pascal's Triangle
// Input: row r and column c, both using 1-based indexing.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;
using System.Numerics;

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
        int r = ReadInt();
        int c = ReadInt();

        if (r <= 0 || c <= 0 || c > r)
        {
            Console.WriteLine(-1);
            return;
        }

        // The required value is nCr, where n = r - 1 and k = c - 1.
        int n = r - 1;
        int k = c - 1;

        // Use the smaller side to reduce the number of calculations.
        if (k > n - k)
            k = n - k;

        BigInteger answer = BigInteger.One;

        for (int i = 1; i <= k; i++)
            answer = answer * (n - k + i) / i;

        // Time: O(min(c - 1, r - c)) BigInteger operations.
        // Space: O(number of digits in the exact result).
        Console.WriteLine(answer);
    }
}
