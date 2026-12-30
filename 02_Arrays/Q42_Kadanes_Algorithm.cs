// Q42 - Maximum Subarray Sum (Kadane's Algorithm)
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
        if (n <= 0) { Console.WriteLine(0); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        long currentSum = numbers[0];
        long maximumSum = numbers[0];

        for (int i = 1; i < n; i++)
        {
            // Start a new subarray or extend the previous subarray.
            if (currentSum + numbers[i] < numbers[i])
                currentSum = numbers[i];
            else
                currentSum = currentSum + numbers[i];

            if (currentSum > maximumSum)
                maximumSum = currentSum;
        }

        // Starting from the first value handles arrays containing only negatives.
        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(maximumSum);
    }
}
