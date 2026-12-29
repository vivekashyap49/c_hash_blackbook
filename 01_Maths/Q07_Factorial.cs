using System;
using System.Numerics;

class Program
{
    // Q7. Calculate n factorial (n!).
    // Input: one non-negative integer n. Output: n!.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n) || n < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        // BigInteger stores factorial values without fixed-width overflow.
        BigInteger factorial = BigInteger.One;

        for (int i = 2; i <= n; i++)
        {
            factorial = factorial * i;
        }

        Console.WriteLine(factorial);
    }
}

// Time: O(n) multiplications.
// Space: O(number of digits in n!).
