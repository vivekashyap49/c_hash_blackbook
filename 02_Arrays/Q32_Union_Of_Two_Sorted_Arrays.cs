// Q32 - Union of Two Sorted Arrays
// Input: n1, n1 sorted integers, n2, then n2 sorted integers.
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

        int n1 = int.Parse(input[inputIndex++]);
        if (n1 < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] first = new int[n1];
        for (int readIndex = 0; readIndex < first.Length; readIndex++)
            first[readIndex] = int.Parse(input[inputIndex++]);
        int n2 = int.Parse(input[inputIndex++]);
        if (n2 < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] second = new int[n2];
        for (int readIndex = 0; readIndex < second.Length; readIndex++)
            second[readIndex] = int.Parse(input[inputIndex++]);
        List<int> union = new List<int>();
        int i = 0;
        int j = 0;

        while (i < n1 || j < n2)
        {
            int nextValue;

            if (j >= n2 || (i < n1 && first[i] < second[j]))
            {
                nextValue = first[i];
                i++;
            }
            else if (i >= n1 || second[j] < first[i])
            {
                nextValue = second[j];
                j++;
            }
            else
            {
                // Equal values occur in both arrays; add the value only once.
                nextValue = first[i];
                i++;
                j++;
            }

            if (union.Count == 0 || union[union.Count - 1] != nextValue)
                union.Add(nextValue);
        }

        // Time: O(n1 + n2). Extra space: O(n1 + n2) for the result.
        Console.WriteLine(string.Join(" ", union));
    }
}
