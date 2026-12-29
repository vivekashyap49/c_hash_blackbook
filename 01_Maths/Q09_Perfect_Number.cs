using System;

class Program
{
    // Q9. A perfect number equals the sum of its positive proper divisors.
    // Input: one positive integer n. Output: true or false.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n) || n <= 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        if (n == 1)
        {
            Console.WriteLine("false");
            return;
        }

        long divisorSum = 1;

        for (int i = 2; i <= n / i; i++)
        {
            if (n % i == 0)
            {
                divisorSum = divisorSum + i;
                int pairedDivisor = n / i;

                if (pairedDivisor != i)
                {
                    divisorSum = divisorSum + pairedDivisor;
                }
            }
        }

        Console.WriteLine(divisorSum == n ? "true" : "false");
    }
}

// Time: O(sqrt(n)).
// Space: O(1).
