using System;
using System.Collections.Generic;

class Program
{
    // Q6. Print all positive divisors of n in ascending order.
    // Input: one positive integer n. Output example: [1, 2, 3, 6].
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n) || n <= 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        List<int> divisors = new List<int>();
        List<int> largerDivisors = new List<int>();

        // Divisors occur in pairs: i and n / i.
        for (int i = 1; i <= n / i; i++)
        {
            if (n % i == 0)
            {
                divisors.Add(i);

                if (i != n / i)
                {
                    largerDivisors.Add(n / i);
                }
            }
        }

        // Append the larger divisors in reverse order to keep sorting.
        for (int i = largerDivisors.Count - 1; i >= 0; i--)
        {
            divisors.Add(largerDivisors[i]);
        }

        Console.WriteLine("[" + string.Join(", ", divisors) + "]");
    }
}

// Time: O(sqrt(n) + d), where d is the number of divisors.
// Space: O(d).
