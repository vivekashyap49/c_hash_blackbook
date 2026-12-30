using System;

// Check whether n is prime.
class Solution
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        bool isPrime = n >= 2;

        for (int i = 2; isPrime && i <= n / i; i++)
        {
            if (n % i == 0)
            {
                isPrime = false;
                break;
            }
        }

        Console.WriteLine(isPrime ? "true" : "false");
    }
}

// Time: O(sqrt(n)); space: O(1).
