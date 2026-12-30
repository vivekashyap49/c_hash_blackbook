// Q23 - Linear Search
// Input: n, n array integers, then target.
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
        int target = int.Parse(input[inputIndex++]);
        int answer = -1;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == target)
            {
                answer = i;
                break; // First match has the smallest index.
            }
        }

        // Time: O(n). Extra space: O(n) for the input array.
        Console.WriteLine(answer);
    }
}
