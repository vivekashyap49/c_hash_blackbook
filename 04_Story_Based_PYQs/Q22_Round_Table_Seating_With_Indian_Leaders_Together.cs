// Q22 - Round Table Seating With the Indian President and Prime Minister Together
// Input: Number of members N (N >= 2).
// Output: Number of arrangements.
//
// IMPORTANT: The Blackbook's examples use this formula:
// 2 * (N - 1)!
// This is followed here to match the given expected outputs:
// N = 4 -> 12, N = 10 -> 725760.
//
// Note: The standard rotationally-equivalent circular seating formula differs.
// The program deliberately follows the Blackbook's sample-based convention.

using System;
using System.Numerics;

class Program
{
    static void Main()
    {
        int n;

        if (!int.TryParse(Console.ReadLine(), out n) || n < 2)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        BigInteger factorial = BigInteger.One;

        for (int i = 2; i <= n - 1; i++)
        {
            factorial = factorial * i;
        }

        BigInteger arrangements = 2 * factorial;

        Console.WriteLine(arrangements);

        // Time Complexity: O(n) BigInteger multiplications.
        // Extra Space: Depends on the number of digits in the factorial.
    }
}
