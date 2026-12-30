using System;

// Check whether an integer is a palindrome.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        long num = n;
        long reverse = 0;

        while (num > 0)
        {
            reverse = reverse * 10 + num % 10;
            num /= 10;
        }

        Console.WriteLine(n == reverse ? "true" : "false");
    }
}

// Time: O(d); space: O(1).
