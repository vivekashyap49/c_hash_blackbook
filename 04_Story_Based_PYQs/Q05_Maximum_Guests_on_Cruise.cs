using System;

// Input: T, T entering counts, then T leaving counts.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int t = int.Parse(input[0]);

        if (t < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long current = 0;
        long max = 0;

        for (int i = 0; i < t; i++)
        {
            long enter = long.Parse(input[i + 1]);
            long leave = long.Parse(input[t + i + 1]);

            if (enter < 0 || leave < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            current += enter - leave;

            if (current < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            max = Math.Max(max, current);
        }

        Console.WriteLine(max);
    }
}

// Time: O(T); extra algorithm space: O(1), excluding input tokens.
