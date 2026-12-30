using System;
using System.Collections.Generic;

// Print all positive divisors in ascending order.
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

        List<int> divisors = new List<int>();

        // Divisors come in pairs.
        for (int i = 1; i <= n / i; i++)
        {
            if (n % i == 0)
            {
                divisors.Add(i);
                if (i != n / i)
                    divisors.Add(n / i);
            }
        }

        divisors.Sort();
        Console.WriteLine("[" + string.Join(", ", divisors) + "]");
    }
}

// Time: O(sqrt(n) + d log d); space: O(d), d is the divisor count.
