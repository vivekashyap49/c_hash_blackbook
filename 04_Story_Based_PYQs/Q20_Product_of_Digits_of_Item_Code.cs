using System;
using System.Numerics;

// Input: non-negative integer written as a digit string.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";

        if (s.Length == 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        BigInteger product = 1;

        foreach (char ch in s)
        {
            if (ch < '0' || ch > '9')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            product *= ch - '0';
        }

        Console.WriteLine(product);
    }
}

// Time: O(d) multiplications; memory depends on product size.
