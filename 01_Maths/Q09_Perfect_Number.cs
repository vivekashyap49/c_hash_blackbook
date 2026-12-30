using System;

// Check whether n equals the sum of its proper divisors.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        if (n <= 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        long sum = n == 1 ? 0 : 1;

        for (int i = 2; i <= n / i; i++)
        {
            if (n % i == 0)
            {
                sum += i;
                if (i != n / i)
                    sum += n / i;
            }
        }

        Console.WriteLine(sum == n ? "true" : "false");
    }
}

// Time: O(sqrt(n)); space: O(1).
