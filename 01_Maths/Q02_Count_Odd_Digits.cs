using System;

class Program
{
    // Q2. Count odd digits in an integer.
    // Input: one integer n. Output: count of odd digits.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!long.TryParse(input, out long n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        string number = n.ToString();
        int oddCount = 0;
        int start = number[0] == '-' ? 1 : 0;

        for (int i = start; i < number.Length; i++)
        {
            int digit = number[i] - '0';

            if (digit % 2 != 0)
            {
                oddCount++;
            }
        }

        Console.WriteLine(oddCount);
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(d) for the string representation.
