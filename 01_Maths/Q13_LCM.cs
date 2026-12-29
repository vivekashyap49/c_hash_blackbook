using System;
using System.Collections.Generic;

class Program
{
    // Q13. Find the Least Common Multiple of two integers.
    // Input: two 32-bit integers, same line or separate lines.
    // Output: non-negative LCM.
    static Queue<string> tokens = new Queue<string>();

    static void Main()
    {
        if (!TryReadInt(out int a) || !TryReadInt(out int b))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        if (a == 0 || b == 0)
        {
            Console.WriteLine(0);
            return;
        }

        long x = Math.Abs((long)a);
        long y = Math.Abs((long)b);
        long first = x;
        long second = y;

        // Find GCD using Euclid's algorithm.
        while (second != 0)
        {
            long remainder = first % second;
            first = second;
            second = remainder;
        }

        // Divide before multiplying to reduce overflow risk.
        long lcm = (x / first) * y;

        Console.WriteLine(lcm);
    }

    static bool TryReadInt(out int value)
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

        return int.TryParse(tokens.Dequeue(), out value);
    }
}

// Time: O(log(min(a, b))).
// Space: O(1), excluding the small input-token queue.
