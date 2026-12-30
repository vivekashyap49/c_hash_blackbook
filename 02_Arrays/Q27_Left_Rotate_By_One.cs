// Q27 - Left Rotate an Array by One Position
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

        if (n > 1)
        {
            int firstValue = numbers[0];

            for (int i = 0; i < n - 1; i++)
                numbers[i] = numbers[i + 1];

            numbers[n - 1] = firstValue;
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(string.Join(" ", numbers));
    }
}
