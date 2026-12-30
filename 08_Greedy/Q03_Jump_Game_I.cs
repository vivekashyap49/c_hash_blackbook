using System;

// Input: n, then n nonnegative maximum jump lengths.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0 || !int.TryParse(input[0], out int n) ||
            n < 0 || input.Length - 1 < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[i + 1], out arr[i]) || arr[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        if (n == 0)
        {
            Console.WriteLine("false");
            return;
        }

        long farthest = 0;

        for (int i = 0; i < n; i++)
        {
            if (i > farthest)
            {
                Console.WriteLine("false");
                return;
            }

            farthest = Math.Max(farthest, (long)i + arr[i]);

            if (farthest >= n - 1)
            {
                Console.WriteLine("true");
                return;
            }
        }

        Console.WriteLine("false");
    }
}

// Time: O(n); extra algorithm space: O(1), excluding input.
