using System;

class Program
{
    // Q3. Reverse the digits of an integer. The sign is preserved.
    // Input: one integer n. Output: reversed number.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!long.TryParse(input, out long n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        string number = n.ToString();
        bool isNegative = number[0] == '-';
        int start = isNegative ? 1 : 0;
        long reversed = 0;

        for (int i = number.Length - 1; i >= start; i--)
        {
            int digit = number[i] - '0';

            if (reversed > (long.MaxValue - digit) / 10)
            {
                Console.WriteLine("Overflow");
                return;
            }

            reversed = reversed * 10 + digit;
        }

        if (isNegative)
        {
            reversed = -reversed;
        }

        Console.WriteLine(reversed);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(d) for the string representation.
