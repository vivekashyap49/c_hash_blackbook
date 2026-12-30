using System;

// Input: T followed by T values of N (1 <= N < 1000000).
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

        for (int i = 1; i <= t; i++)
        {
            long n = long.Parse(input[i]);
            if (n <= 0 || n >= 1000000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            Console.WriteLine(n * (n - 1) / 2);
        }
    }
}

// Time: O(T); extra algorithm space: O(1).
