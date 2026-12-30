// Q31 - Find the Missing Number from 0 to N
// Input: n, followed by n distinct integers from 0 to n.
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
        long expectedSum = (long)n * (n + 1) / 2;
        long actualSum = 0;

        for (int i = 0; i < n; i++)
            actualSum = actualSum + numbers[i];

        long missingNumber = expectedSum - actualSum;

        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(missingNumber);
    }
}
