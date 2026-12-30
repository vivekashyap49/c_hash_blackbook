// Q45 - Elements Appearing More Than N / 3 Times
// Input: n, followed by n integers.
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
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        int candidate1 = 0;
        int candidate2 = 0;
        int count1 = 0;
        int count2 = 0;

        // At most two different values can appear more than n / 3 times.
        for (int i = 0; i < n; i++)
        {
            int value = numbers[i];

            if (count1 > 0 && value == candidate1)
                count1++;
            else if (count2 > 0 && value == candidate2)
                count2++;
            else if (count1 == 0)
            {
                candidate1 = value;
                count1 = 1;
            }
            else if (count2 == 0)
            {
                candidate2 = value;
                count2 = 1;
            }
            else
            {
                count1--;
                count2--;
            }
        }

        // Verify both candidates.
        count1 = 0;
        count2 = 0;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == candidate1)
                count1++;
            else if (numbers[i] == candidate2)
                count2++;
        }

        List<int> answer = new List<int>();

        if (count1 > n / 3)
            answer.Add(candidate1);

        if (count2 > n / 3 && candidate2 != candidate1)
            answer.Add(candidate2);

        answer.Sort();

        // Time: O(n). Extra space: O(1), excluding the input and result.
        Console.WriteLine(string.Join(" ", answer));
    }
}
