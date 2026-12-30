using System;
using System.Collections.Generic;

// Input: n followed by n integers.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);

        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        HashSet<long> set = new HashSet<long>();
        for (int i = 1; i <= n; i++)
            set.Add(int.Parse(input[i]));

        int max = 0;

        foreach (long value in set)
        {
            if (!set.Contains(value - 1))
            {
                long current = value;
                int count = 1;

                while (set.Contains(current + 1))
                {
                    current++;
                    count++;
                }

                max = Math.Max(max, count);
            }
        }

        Console.WriteLine(max);
    }
}

// Time: O(n) average; space: O(n).
