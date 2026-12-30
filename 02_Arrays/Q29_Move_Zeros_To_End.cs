// Q29 - Move All Zeros to the End
// Input: n, followed by n integers.
// Prints only the answer for online-judge compatibility.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int n = int.Parse(input[inputIndex++]);
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        int nextPosition = 0;

        // Copy non-zero values in their original order.
        for (int i = 0; i < n; i++)
        {
            if (numbers[i] != 0)
            {
                numbers[nextPosition] = numbers[i];
                nextPosition++;
            }
        }

        // Fill the remaining positions with zero.
        while (nextPosition < n)
        {
            numbers[nextPosition] = 0;
            nextPosition++;
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(string.Join(" ", numbers));
    }
}
