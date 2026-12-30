using System;

// Input: n k j m p (n monkeys, m bananas, p peanuts, k/j portion sizes).
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        if (input.Length < 5 ||
            !long.TryParse(input[0], out long n) ||
            !long.TryParse(input[1], out long k) ||
            !long.TryParse(input[2], out long j) ||
            !long.TryParse(input[3], out long m) ||
            !long.TryParse(input[4], out long p) ||
            n <= 0 || m < 0 || p < 0 || k <= 0 || j <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Count full portions, then one monkey for any leftovers.
        // Cap each subtraction at the remaining monkeys to avoid overflow.
        long remaining = n;
        remaining -= Math.Min(remaining, m / k);
        remaining -= Math.Min(remaining, p / j);

        if (remaining > 0 && (m % k != 0 || p % j != 0))
            remaining--;

        Console.WriteLine("Number of Monkeys left on the Tree:" + remaining);
    }
}

// Time and extra algorithm space: O(1).
