using System;
using System.Numerics;

class Program
{
    // Q8. Check whether n equals the sum of its digits raised
    // to the power of the number of digits.
    // Input: one non-negative integer n. Output: true or false.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!long.TryParse(input, out long n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        if (n < 0)
        {
            Console.WriteLine("false");
            return;
        }

        long remaining = n;
        int digitCount = 0;

        // Count digits. Zero has exactly one digit.
        do
        {
            digitCount++;
            remaining = remaining / 10;
        }
        while (remaining > 0);

        remaining = n;
        BigInteger sum = BigInteger.Zero;

        do
        {
            int digit = (int)(remaining % 10);
            BigInteger power = BigInteger.One;

            for (int i = 0; i < digitCount; i++)
            {
                power = power * digit;
            }

            sum = sum + power;
            remaining = remaining / 10;
        }
        while (remaining > 0);

        Console.WriteLine(sum == n ? "true" : "false");
    }
}

// Time: O(d^2) multiplications, where d is the number of digits.
// Space: O(number of digits in the calculated sum).
