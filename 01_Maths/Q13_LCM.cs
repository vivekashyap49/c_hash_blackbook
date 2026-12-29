using System;

class Program
{
    // Q13. Find the Least Common Multiple of two integers.
    // Input: two 32-bit integers, one per line. Output: non-negative LCM.
    static void Main()
    {
        string? firstInput = Console.ReadLine();
        string? secondInput = Console.ReadLine();

        if (!int.TryParse(firstInput, out int a) ||
            !int.TryParse(secondInput, out int b))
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
}

// Time: O(log(min(a, b))).
// Space: O(1).
