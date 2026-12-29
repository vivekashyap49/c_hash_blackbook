using System;

class Program
{
    // Q4. Check whether an integer reads the same forward and backward.
    // Input: one 32-bit integer n. Output: true or false.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        // Negative numbers are not palindromes.
        if (n < 0)
        {
            Console.WriteLine("false");
            return;
        }

        long original = n;
        long remaining = n;
        long reversed = 0;

        while (remaining > 0)
        {
            long digit = remaining % 10;
            reversed = reversed * 10 + digit;
            remaining = remaining / 10;
        }

        Console.WriteLine(original == reversed ? "true" : "false");
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(1).
