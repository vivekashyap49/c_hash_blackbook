// Q44 - Majority Element (More Than N / 2 Times)
// Input: n, followed by n integers. A majority element is guaranteed.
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
        int candidate = 0;
        int count = 0;

        // Boyer-Moore Voting: find a possible majority element.
        for (int i = 0; i < n; i++)
        {
            if (count == 0)
            {
                candidate = numbers[i];
                count = 1;
            }
            else if (numbers[i] == candidate)
            {
                count++;
            }
            else
            {
                count--;
            }
        }

        // Verify the candidate by counting it again.
        int occurrences = 0;
        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == candidate)
                occurrences++;
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(occurrences > n / 2 ? candidate : -1);
    }
}
