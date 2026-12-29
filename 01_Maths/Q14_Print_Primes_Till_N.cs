using System;
using System.Collections.Generic;

class Program
{
    // Q14. Print every prime number in the inclusive range [1, n].
    // Input: one integer n. Output example: [2, 3, 5, 7].
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n) || n < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        if (n < 2)
        {
            Console.WriteLine("[]");
            return;
        }

        bool[] isPrime = new bool[n + 1];

        for (int i = 2; i <= n; i++)
        {
            isPrime[i] = true;
        }

        // Sieve of Eratosthenes.
        for (int i = 2; i <= n / i; i++)
        {
            if (isPrime[i])
            {
                for (long j = (long)i * i; j <= n; j = j + i)
                {
                    isPrime[(int)j] = false;
                }
            }
        }

        List<int> primes = new List<int>();

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                primes.Add(i);
            }
        }

        Console.WriteLine("[" + string.Join(", ", primes) + "]");
    }
}

// Time: O(n log log n).
// Space: O(n).
