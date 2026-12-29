using System;
using System.Collections.Generic;

class Program
{
    // Q12. Find the Greatest Common Divisor of two integers.
    // Input: two integers. They may be on the same line or separate lines.
    // Output: non-negative GCD.
    static Queue<string> tokens = new Queue<string>();

    static void Main()
    {
        if (!TryReadLong(out long a) || !TryReadLong(out long b))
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

    static bool TryReadLong(out long value)
    {
        while (tokens.Count == 0)
        {
            string? line = Console.ReadLine();

            if (line == null)
            {
                value = 0;
                return false;
            }

            string[] parts = line.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            for (int i = 0; i < parts.Length; i++)
            {
                tokens.Enqueue(parts[i]);
            }
        }

        return long.TryParse(tokens.Dequeue(), out value);
    }
}

// Time: O(log(min(a, b))).
// Space: O(1), excluding the small input-token queue.
