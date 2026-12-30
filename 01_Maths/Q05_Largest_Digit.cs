using System;

// Find the largest digit.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        long num = Math.Abs((long)n);
        int largest = 0;

        while (num > 0)
        {
            int digit = (int)(num % 10);
            if (digit > largest)
                largest = digit;

            num /= 10;
        }

        Console.WriteLine(largest);
    }
}

// Time: O(d); space: O(1).
