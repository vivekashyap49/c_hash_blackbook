using System;

// Input: N from 1 through 100; toggle the bits in its binary width.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > 100)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int mask = 1;

        while (mask < n)
            mask = (mask << 1) | 1;

        Console.WriteLine(n ^ mask);
    }
}

// Time: O(log n); space: O(1).
