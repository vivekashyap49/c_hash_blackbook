using System;

// Reverse a number, preserving its sign.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        long num = Math.Abs((long)n);
        long reverse = 0;

        while (num > 0)
        {
            reverse = reverse * 10 + num % 10;
            num /= 10;
        }

        if (n < 0)
            reverse = -reverse;

        Console.WriteLine(reverse);
    }
}

// Time: O(d); space: O(1).
