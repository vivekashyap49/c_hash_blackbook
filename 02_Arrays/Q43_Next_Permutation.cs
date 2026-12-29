// Q43 - Next Permutation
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

        // Step 1: Find the first position from the right where order increases.
        int pivot = n - 2;
        while (pivot >= 0 && numbers[pivot] >= numbers[pivot + 1])
            pivot--;

        if (pivot >= 0)
        {
            // Step 2: Find the rightmost value greater than the pivot value.
            int nextGreater = n - 1;
            while (numbers[nextGreater] <= numbers[pivot])
                nextGreater--;

            // Step 3: Swap the pivot and the next greater value.
            int temporary = numbers[pivot];
            numbers[pivot] = numbers[nextGreater];
            numbers[nextGreater] = temporary;
        }

        // Step 4: Reverse the suffix to make it as small as possible.
        int left = pivot + 1;
        int right = n - 1;

        while (left < right)
        {
            int temporary = numbers[left];
            numbers[left] = numbers[right];
            numbers[right] = temporary;
            left++;
            right--;
        }

        // If no pivot exists, this reverses the last permutation to ascending order.
        // Time: O(n). Extra space: O(1), excluding the input array.
        PrintArray(numbers);
    }
}
