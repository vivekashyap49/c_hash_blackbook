// Q30 - Remove Duplicates from a Sorted Array
// Input: n, followed by n integers in non-decreasing order.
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

        if (n == 0)
        {
            Console.WriteLine(0);
            return;
        }

        int uniqueCount = 1;

        for (int i = 1; i < n; i++)
        {
            if (numbers[i] != numbers[uniqueCount - 1])
            {
                numbers[uniqueCount] = numbers[i];
                uniqueCount++;
            }
        }

        // The first uniqueCount positions now contain the unique values.
        // The problem asks for the count, so only the count is printed.
        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(uniqueCount);
    }
}
