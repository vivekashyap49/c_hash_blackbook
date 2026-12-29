// Q25 - Second Largest Distinct Element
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
        if (n <= 0) { Console.WriteLine(-1); return; }

        int[] numbers = ReadArray(n);
        int largest = numbers[0];
        int secondLargest = 0;
        bool hasSecondLargest = false;

        for (int i = 1; i < n; i++)
        {
            if (numbers[i] > largest)
            {
                secondLargest = largest;
                largest = numbers[i];
                hasSecondLargest = true;
            }
            else if (numbers[i] < largest)
            {
                if (!hasSecondLargest || numbers[i] > secondLargest)
                {
                    secondLargest = numbers[i];
                    hasSecondLargest = true;
                }
            }
        }

        // Repeated copies of the largest value are not a second distinct value.
        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(hasSecondLargest ? secondLargest : -1);
    }
}
