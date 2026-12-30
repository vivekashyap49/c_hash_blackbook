// Q35 - Rearrange Array Elements by Sign
// Input: n (even), followed by n values with equal positive and negative counts.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int n = int.Parse(input[inputIndex++]);
        if (n < 0 || n % 2 != 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        List<int> positive = new List<int>();
        List<int> negative = new List<int>();
        bool validInput = true;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] > 0)
                positive.Add(numbers[i]);
            else if (numbers[i] < 0)
                negative.Add(numbers[i]);
            else
                validInput = false; // The question specifies positive and negative values.
        }

        if (!validInput || positive.Count != negative.Count)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] answer = new int[n];
        int position = 0;

        // Put one positive value and then one negative value.
        // The order within each group stays unchanged.
        for (int i = 0; i < positive.Count; i++)
        {
            answer[position] = positive[i];
            position++;
            answer[position] = negative[i];
            position++;
        }

        // Time: O(n). Extra space: O(n).
        Console.WriteLine(string.Join(" ", answer));
    }
}
