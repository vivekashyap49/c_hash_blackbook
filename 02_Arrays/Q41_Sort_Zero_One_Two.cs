// Q41 - Sort an Array of 0s, 1s and 2s
// Input: n, followed by n values; every value must be 0, 1 or 2.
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

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] != 0 && numbers[i] != 1 && numbers[i] != 2)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int low = 0;
        int middle = 0;
        int high = n - 1;

        // Dutch National Flag algorithm.
        while (middle <= high)
        {
            if (numbers[middle] == 0)
            {
                int temporary = numbers[low];
                numbers[low] = numbers[middle];
                numbers[middle] = temporary;
                low++;
                middle++;
            }
            else if (numbers[middle] == 1)
            {
                middle++;
            }
            else
            {
                int temporary = numbers[middle];
                numbers[middle] = numbers[high];
                numbers[high] = temporary;
                high--;
                // Check the swapped value before moving middle.
            }
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        PrintArray(numbers);
    }
}
