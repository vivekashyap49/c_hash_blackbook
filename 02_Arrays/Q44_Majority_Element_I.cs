// Q44 - Majority Element (More Than N / 2 Times)
// Input: n, followed by n integers. A majority element is guaranteed.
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
        if (n <= 0) { Console.WriteLine(-1); return; }

        int[] numbers = ReadArray(n);
        int candidate = 0;
        int count = 0;

        // Boyer-Moore Voting: find a possible majority element.
        for (int i = 0; i < n; i++)
        {
            if (count == 0)
            {
                candidate = numbers[i];
                count = 1;
            }
            else if (numbers[i] == candidate)
            {
                count++;
            }
            else
            {
                count--;
            }
        }

        // Verify the candidate by counting it again.
        int occurrences = 0;
        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == candidate)
                occurrences++;
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(occurrences > n / 2 ? candidate : -1);
    }
}
