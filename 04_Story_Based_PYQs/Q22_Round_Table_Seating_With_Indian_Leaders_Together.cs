using System;
using System.Numerics;

// Input: N >= 2. Follow the Blackbook sample formula 2 * (N-1)!.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 2)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        BigInteger answer = 2;

        for (int i = 2; i < n; i++)
            answer *= i;

        Console.WriteLine(answer);
    }
}

// Time: O(n) multiplications; space depends on result size.
