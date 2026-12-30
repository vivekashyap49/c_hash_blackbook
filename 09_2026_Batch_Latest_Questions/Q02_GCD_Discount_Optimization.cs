using System;
using System.Numerics;

// Input: n, n positive prices. Subtract their GCD once; any item is optimal.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0 || !int.TryParse(input[0], out int n) ||
            n <= 0 || input.Length - 1 < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long gcd = 0;
        BigInteger total = 0;

        for (int i = 1; i <= n; i++)
        {
            if (!long.TryParse(input[i], out long price) || price <= 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            total += price;

            // Euclidean algorithm.
            long a = gcd;
            long b = price;

            while (b != 0)
            {
                long rem = a % b;
                a = b;
                b = rem;
            }

            gcd = a;
        }

        // Every item is equally optimal; choose index 1.
        Console.WriteLine("1 " + (total - gcd));
    }
}

// Time: O(n log(maxPrice)) GCD operations plus BigInteger addition; exact sum avoids overflow.
