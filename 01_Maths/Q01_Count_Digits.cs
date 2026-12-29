using System;

class Program
{
    // Q1. Count the digits in an integer.
    // Input: one integer n. Output: number of digits.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!long.TryParse(input, out long n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        // ToString also handles long.MinValue safely.
        string number = n.ToString();
        int start = number[0] == '-' ? 1 : 0;
        int digitCount = number.Length - start;

        Console.WriteLine(digitCount);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(d) for the string representation.
