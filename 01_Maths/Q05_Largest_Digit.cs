using System;

class Program
{
    // Q5. Find the largest digit in an integer.
    // Input: one 32-bit integer n. Output: largest digit.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        long remaining = Math.Abs((long)n);
        int largestDigit = 0;

        // Do-while also processes n = 0.
        do
        {
            int digit = (int)(remaining % 10);

            if (digit > largestDigit)
            {
                largestDigit = digit;
            }

            remaining = remaining / 10;
        }
        while (remaining > 0);

        Console.WriteLine(largestDigit);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(1).
