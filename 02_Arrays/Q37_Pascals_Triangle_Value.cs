// Q37 - Find a Value in Pascal's Triangle
// Input: row r and column c, both using 1-based indexing.
// Prints only the answer for online-judge compatibility.

using System;
using System.Numerics;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int r = int.Parse(input[inputIndex++]);
        int c = int.Parse(input[inputIndex++]);

        if (r <= 0 || c <= 0 || c > r)
        {
            Console.WriteLine(-1);
            return;
        }

        // The required value is nCr, where n = r - 1 and k = c - 1.
        int n = r - 1;
        int k = c - 1;

        // Use the smaller side to reduce the number of calculations.
        if (k > n - k)
            k = n - k;

        BigInteger answer = BigInteger.One;

        for (int i = 1; i <= k; i++)
            answer = answer * (n - k + i) / i;

        // Time: O(min(c - 1, r - c)) BigInteger operations.
        // Space: O(number of digits in the exact result).
        Console.WriteLine(answer);
    }
}
