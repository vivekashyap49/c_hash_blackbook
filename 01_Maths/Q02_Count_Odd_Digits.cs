using System;

class Program
{
    // Q2. Count odd digits in an integer.
    // Input: one 32-bit integer n. Output: count of odd digits.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        long remaining = Math.Abs((long)n);
        int oddCount = 0;

        while (remaining > 0)
        {
            long digit = remaining % 10;

            if (digit % 2 != 0)
            {
                oddCount++;
            }

            remaining = remaining / 10;
        }

        Console.WriteLine(oddCount);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(1).
