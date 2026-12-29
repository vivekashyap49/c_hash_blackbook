using System;

class Program
{
    // Q1. Count the digits in an integer.
    // Input: one 32-bit integer n. Output: number of digits.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        // Convert to long before taking the absolute value.
        long remaining = Math.Abs((long)n);
        int digitCount = 0;

        // Do-while is used because zero also has one digit.
        do
        {
            digitCount++;
            remaining = remaining / 10;
        }
        while (remaining > 0);

        Console.WriteLine(digitCount);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(1).
