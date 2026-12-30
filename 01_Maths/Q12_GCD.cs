using System;
using System.Numerics;

// Find GCD of two integers (same or separate lines).
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        BigInteger a = BigInteger.Abs(long.Parse(input[0]));
        BigInteger b = BigInteger.Abs(long.Parse(input[1]));

        // Euclidean algorithm; BigInteger also handles long.MinValue.
        while (b != 0)
        {
            BigInteger temp = a % b;
            a = b;
            b = temp;
        }

        Console.WriteLine(a);
    }
}

// Time: O(log(min(|a|, |b|))) divisions for nonzero inputs.
