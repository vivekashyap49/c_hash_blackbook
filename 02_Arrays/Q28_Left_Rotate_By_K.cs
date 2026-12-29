// Q28 - Left Rotate an Array by K Positions
// Input: n, n array integers, then non-negative k.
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
        int k = ReadInt();

        if (k < 0) { Console.WriteLine("INVALID INPUT"); return; }

        if (n > 0)
        {
            k = k % n;

            // Reverse the first k values.
            int left = 0;
            int right = k - 1;
            while (left < right)
            {
                int temporary = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temporary;
                left++;
                right--;
            }

            // Reverse the remaining values.
            left = k;
            right = n - 1;
            while (left < right)
            {
                int temporary = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temporary;
                left++;
                right--;
            }

            // Reverse the complete array.
            left = 0;
            right = n - 1;
            while (left < right)
            {
                int temporary = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temporary;
                left++;
                right--;
            }
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        PrintArray(numbers);
    }
}
