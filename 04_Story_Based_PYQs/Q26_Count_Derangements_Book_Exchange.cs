using System;

// Input: N from 1 through 1000000. Modulus is 100000007.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > 1000000)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        const long MOD = 100000007;
        long a = 1; // D(0)
        long b = 0; // D(1)

        for (int i = 2; i <= n; i++)
        {
            long c = (i - 1) * (a + b) % MOD;
            a = b;
            b = c;
        }

        Console.WriteLine(b);
    }
}

// Time: O(n); space: O(1).
