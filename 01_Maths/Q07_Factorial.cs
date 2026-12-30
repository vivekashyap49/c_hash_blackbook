using System;
using System.Numerics;

// Calculate n factorial.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        if (n < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        BigInteger factorial = 1;

        for (long i = 2; i <= n; i++)
            factorial *= i;

        Console.WriteLine(factorial);
    }
}

// Time: O(n) multiplications; space depends on the digits of n!.
