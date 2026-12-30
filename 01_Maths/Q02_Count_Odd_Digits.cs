using System;

// Count odd digits.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        long num = Math.Abs((long)n);
        int count = 0;

        while (num > 0)
        {
            if ((num % 10) % 2 != 0)
                count++;

            num /= 10;
        }

        Console.WriteLine(count);
    }
}

// Time: O(d); space: O(1).
