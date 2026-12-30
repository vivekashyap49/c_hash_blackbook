using System;

// Input: n, then n non-negative stock prices.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);
        if (n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long min = long.MaxValue;
        long profit = 0;

        for (int i = 1; i <= n; i++)
        {
            long price = long.Parse(input[i]);

            if (price < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            min = Math.Min(min, price);
            profit = Math.Max(profit, price - min);
        }

        Console.WriteLine(profit);
    }
}

// Time: O(n); extra algorithm space: O(1).
