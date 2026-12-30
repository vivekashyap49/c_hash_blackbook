using System;

// Input: n. Print any n-digit number whose squared-digit sum is a perfect square.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // 1 followed by zeroes has squared-digit sum 1.
        Console.Write("1");

        for (int i = 1; i < n; i++)
            Console.Write("0");

        Console.WriteLine();
    }
}

// Time: O(n); extra algorithm space: O(1).
