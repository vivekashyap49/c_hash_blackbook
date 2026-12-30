// Q26 - Maximum Consecutive Ones
// Input: n, followed by n binary values (0 or 1).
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
        int currentCount = 0;
        int maximumCount = 0;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == 1)
            {
                currentCount++;
                if (currentCount > maximumCount)
                    maximumCount = currentCount;
            }
            else
            {
                currentCount = 0;
            }
        }

        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(maximumCount);
    }
}
