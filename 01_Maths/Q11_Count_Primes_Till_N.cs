using System;

class Program
{
    // Q11. Count prime numbers in the inclusive range [1, n].
    // Input: one integer n. Output: number of primes <= n.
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
            Console.WriteLine(0);
            return;
        }

        bool[] isPrime = new bool[n + 1];

        for (int i = 2; i <= n; i++)
        {
            isPrime[i] = true;
        }

        // Sieve of Eratosthenes: mark multiples of each prime as non-prime.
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

        int primeCount = 0;

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                primeCount++;
            }
        }

        Console.WriteLine(primeCount);
    }
}

// Time: O(n log log n).
// Space: O(n).
