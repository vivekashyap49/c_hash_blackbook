using System;

class Program
{
    // Q3. Reverse the digits of an integer. The sign is preserved.
    // Input: one 32-bit integer n. Output: reversed number.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        long remaining = Math.Abs((long)n);
        long reversed = 0;

        while (remaining > 0)
        {
            long digit = remaining % 10;
            reversed = reversed * 10 + digit;
            remaining = remaining / 10;
        }

        if (n < 0)
        {
            reversed = -reversed;
        }

        Console.WriteLine(reversed);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(1).
