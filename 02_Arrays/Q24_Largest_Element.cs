// Q24 - Largest Element in an Array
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
        if (n <= 0) { Console.WriteLine(-1); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        int largest = numbers[0];

        for (int i = 1; i < n; i++)
        {
            if (numbers[i] > largest)
                largest = numbers[i];
        }

        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(largest);
    }
}
