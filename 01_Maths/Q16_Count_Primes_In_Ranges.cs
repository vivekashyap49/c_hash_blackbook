using System;
using System.Collections.Generic;

class Program
{
    // Q16. Count primes in each inclusive range [L, R].
    // Input: q, followed by q pairs L R. Spaces and line breaks are accepted.
    // Output: one prime count for each range.
    static Queue<string> tokens = new Queue<string>();

    static void Main()
    {
        if (!TryReadInt(out int q) || q < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        int[] left = new int[q];
        int[] right = new int[q];
        int maximumRight = 2;

        for (int i = 0; i < q; i++)
        {
            if (!TryReadInt(out left[i]) || !TryReadInt(out right[i]))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            if (right[i] > maximumRight)
            {
                maximumRight = right[i];
            }
        }

        bool[] isPrime = BuildSieve(maximumRight);

        // prefix[i] = number of primes from 1 through i.
        int[] prefix = new int[maximumRight + 1];

        for (int i = 1; i <= maximumRight; i++)
        {
            prefix[i] = prefix[i - 1];

            if (i >= 2 && isPrime[i])
            {
                prefix[i]++;
            }
        }

        for (int i = 0; i < q; i++)
        {
            if (left[i] > right[i])
            {
                Console.WriteLine("Invalid range");
                continue;
            }

            int start = Math.Max(2, left[i]);

            if (start > right[i])
            {
                Console.WriteLine(0);
            }
            else
            {
                int count = prefix[right[i]] - prefix[start - 1];
                Console.WriteLine(count);
            }
        }
    }

    // Reads integer tokens even when input values share a line.
    static bool TryReadInt(out int value)
    {
        while (tokens.Count == 0)
        {
            string? line = Console.ReadLine();

            if (line == null)
            {
                value = 0;
                return false;
            }

            string[] parts = line.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            for (int i = 0; i < parts.Length; i++)
            {
                tokens.Enqueue(parts[i]);
            }
        }

        return int.TryParse(tokens.Dequeue(), out value);
    }

    static bool[] BuildSieve(int limit)
    {
        bool[] isPrime = new bool[limit + 1];

        for (int i = 2; i <= limit; i++)
        {
            isPrime[i] = true;
        }

        for (int i = 2; i <= limit / i; i++)
        {
            if (isPrime[i])
            {
                for (long j = (long)i * i; j <= limit; j = j + i)
                {
                    isPrime[(int)j] = false;
                }
            }
        }

        return isPrime;
    }
}

// Time: O(M log log M + q), where M is the largest right endpoint.
// Space: O(M + q).
