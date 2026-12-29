using System;

class Program
{
    // Q12. Find the Greatest Common Divisor of two integers.
    // Input: two integers, one per line. Output: non-negative GCD.
    static void Main()
    {
        string? firstInput = Console.ReadLine();
        string? secondInput = Console.ReadLine();

        if (!long.TryParse(firstInput, out long a) ||
            !long.TryParse(secondInput, out long b))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        // Convert to unsigned magnitudes safely, even for long.MinValue.
        ulong x = a < 0 ? (ulong)(-(a + 1)) + 1 : (ulong)a;
        ulong y = b < 0 ? (ulong)(-(b + 1)) + 1 : (ulong)b;

        // Euclidean algorithm.
        while (y != 0)
        {
            ulong remainder = x % y;
            x = y;
            y = remainder;
        }

        Console.WriteLine(x);
    }
}

// Time: O(log(min(a, b))).
// Space: O(1).
