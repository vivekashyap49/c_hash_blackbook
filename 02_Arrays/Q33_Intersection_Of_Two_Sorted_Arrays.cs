// Q33 - Intersection of Two Sorted Arrays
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
        List<int> intersection = new List<int>();
        int i = 0;
        int j = 0;

        while (i < n1 && j < n2)
        {
            if (first[i] == second[j])
            {
                intersection.Add(first[i]);
                i++;
                j++;
            }
            else if (first[i] < second[j])
            {
                i++;
            }
            else
            {
                j++;
            }
        }

        // Advancing both pointers on equality preserves common duplicate counts.
        // Time: O(n1 + n2). Extra space: O(min(n1, n2)) for the result.
        Console.WriteLine(string.Join(" ", intersection));
    }
}
