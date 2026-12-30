using System;

// Count primes from 1 to n.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        if (n < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        bool[] isPrime = new bool[n + 1];

        for (int i = 2; i <= n; i++)
            isPrime[i] = true;

        // Mark multiples of each prime.
        for (int i = 2; i <= n / i; i++)
        {
            if (isPrime[i])
            {
                for (long j = (long)i * i; j <= n; j += i)
                    isPrime[(int)j] = false;
            }
        }

        int count = 0;

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
                count++;
        }

        Console.WriteLine(count);
    }
}

// Time: O(n log log n); space: O(n).
