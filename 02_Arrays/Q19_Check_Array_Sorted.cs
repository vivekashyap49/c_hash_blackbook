// Q19 - Check Whether an Array Is Sorted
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
        bool isSorted = true;

        // Non-decreasing order allows equal neighbouring values.
        for (int i = 1; i < n; i++)
        {
            if (numbers[i] < numbers[i - 1])
            {
                isSorted = false;
                break;
            }
        }

        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(isSorted ? "True" : "False");
    }
}
