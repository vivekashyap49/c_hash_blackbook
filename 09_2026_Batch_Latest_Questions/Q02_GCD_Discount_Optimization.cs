// Q02 - GCD-Based Discount Optimization
// Blackbook: 2026 Batch Latest Questions, Question 2.
//
// The discount equals the GCD of all item prices.
// It is applied to exactly one item.
//
// Important observation:
// New total = sum of all prices - GCD of all prices.
// Therefore, every item is an equally good choice.
// This program chooses the first item (1-based index) as one optimal answer.
//
// Input:
// n
// p1 p2 ... pn
//
// Output:
// selectedItemIndex minimumTotalCost
//
// Example:
// Input:
// 3
// 50 100 150
// Output:
// 1 250
//
// Any index from 1 to n is optimal; the program chooses index 1.

using System;
using System.Numerics;

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (input.Length == 0 ||
            !int.TryParse(input[index++], out n) ||
            n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (input.Length - index < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long gcd = 0;
        // The sum of several valid long prices may exceed long.MaxValue.
        BigInteger total = BigInteger.Zero;

        for (int i = 0; i < n; i++)
        {
            long price;

            if (!long.TryParse(input[index++], out price) || price <= 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            total += price;
            gcd = FindGCD(gcd, price);
        }

        // The GCD is not greater than any positive item price.
        // So applying it to any one item never makes that price negative.
        BigInteger minimumTotalCost = total - gcd;

        // All items give the same minimum total. Choose the first item.
        int selectedItemIndex = 1;

        Console.WriteLine(selectedItemIndex + " " + minimumTotalCost);

        // Time Complexity: O(n * log(maxPrice))
        // Extra Space: O(n) for input tokens; BigInteger stores the exact total.
    }

    static long FindGCD(long a, long b)
    {
        while (b != 0)
        {
            long remainder = a % b;
            a = b;
            b = remainder;
        }

        return a;
    }
}
