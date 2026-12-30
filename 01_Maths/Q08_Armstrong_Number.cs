using System;
using System.Numerics;

// Check whether a number is an Armstrong number.
class Solution
{
    static void Main(string[] args)
    {
        long n = long.Parse(Console.ReadLine());
        if (n < 0)
        {
            Console.WriteLine("false");
            return;
        }

        int digits = n.ToString().Length;
        long num = n;
        BigInteger sum = 0;

        while (num > 0)
        {
            int digit = (int)(num % 10);
            BigInteger power = 1;

            for (int i = 0; i < digits; i++)
                power *= digit;

            sum += power;
            num /= 10;
        }

        Console.WriteLine(sum == n ? "true" : "false");
    }
}

// Time: O(d^2) multiplications; space depends on the calculated digits.
