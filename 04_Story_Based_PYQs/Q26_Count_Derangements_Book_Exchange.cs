// Q26 - Count Book Exchanges (Derangements)
// Input: Number of books/students N (1 <= N <= 1,000,000).
// Output: Number of ways in which nobody receives their own book,
// modulo 100000007.
//
// This is the derangement recurrence:
// D(0) = 1, D(1) = 0
// D(n) = (n - 1) * (D(n - 1) + D(n - 2))

using System;

class Program
{
    const long MOD = 100000007;

    static void Main()
    {
        int n;

        if (!int.TryParse(Console.ReadLine(), out n) ||
            n < 1 || n > 1000000)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (n == 1)
        {
            Console.WriteLine(0);
            return;
        }

        long previousTwo = 1; // D(0)
        long previousOne = 0; // D(1)

        for (int i = 2; i <= n; i++)
        {
            long current = ((i - 1) * (previousOne + previousTwo)) % MOD;

            previousTwo = previousOne;
            previousOne = current;
        }

        Console.WriteLine(previousOne);

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
