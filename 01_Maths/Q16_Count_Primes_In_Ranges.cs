using System;

// Count primes in each inclusive range L to R.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int q = int.Parse(input[0]);
        if (q < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        int[] left = new int[q];
        int[] right = new int[q];
        int max = 2;

        for (int i = 0; i < q; i++)
        {
            left[i] = int.Parse(input[2 * i + 1]);
            right[i] = int.Parse(input[2 * i + 2]);
            if (right[i] > max)
                max = right[i];
        }

        bool[] isPrime = new bool[max + 1];

        for (int i = 2; i <= max; i++)
            isPrime[i] = true;

        // Mark multiples of each prime.
        for (int i = 2; i <= max / i; i++)
        {
            if (isPrime[i])
            {
                for (long j = (long)i * i; j <= max; j += i)
                    isPrime[(int)j] = false;
            }
        }

        // prefix[i] is the number of primes from 1 through i.
        int[] prefix = new int[max + 1];

        for (int i = 1; i <= max; i++)
        {
            prefix[i] = prefix[i - 1];
            if (isPrime[i])
                prefix[i]++;
        }

        for (int i = 0; i < q; i++)
        {
            int l = Math.Max(2, left[i]);
            int r = right[i];

            if (left[i] > r)
                Console.WriteLine("Invalid range");
            else if (l > r)
                Console.WriteLine(0);
            else
                Console.WriteLine(prefix[r] - prefix[l - 1]);
        }
    }
}

// Time: O(M log log M + q); space: O(M + q).
