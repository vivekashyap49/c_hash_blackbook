using System;

class Program
{
    // Q10. Check whether n is prime.
    // A prime number is greater than 1 and has exactly two positive divisors.
    // Input: one integer n. Output: true or false.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        bool isPrime = n >= 2;

        // Checking up to sqrt(n) is sufficient.
        for (int i = 2; isPrime && i <= n / i; i++)
        {
            if (n % i == 0)
            {
                isPrime = false;
            }
        }

        Console.WriteLine(isPrime ? "true" : "false");
    }
}

// Time: O(sqrt(n)).
// Space: O(1).
