using System;

class Program
{
    // Q5. Find the largest digit in an integer.
    // Input: one integer n. Output: largest digit.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!long.TryParse(input, out long n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        string number = n.ToString();
        int largestDigit = 0;
        int start = number[0] == '-' ? 1 : 0;

        for (int i = start; i < number.Length; i++)
        {
            int digit = number[i] - '0';

            if (digit > largestDigit)
            {
                largestDigit = digit;
            }
        }

        Console.WriteLine(largestDigit);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(d) for the string representation.
