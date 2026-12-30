using System;

// Count the digits of an integer.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        long num = Math.Abs((long)n);
        int count = 0;

        do
        {
            count++;
            num /= 10;
        }
        while (num > 0);

        Console.WriteLine(count);
    }
}

// Time: O(d); space: O(1).
