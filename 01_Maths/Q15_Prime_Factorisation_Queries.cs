using System;
using System.Collections.Generic;

class Program
{
    // Q15. Print the prime factorisation of every number in the query array.
    // Input: n, followed by n positive integers (space-separated or on new lines).
    // Output: one factorisation per line.
    static Queue<string> tokens = new Queue<string>();

    static void Main()
    {
        if (!TryReadInt(out int n) || n < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        for (int i = 0; i < n; i++)
        {
            if (!TryReadInt(out int number) || number < 1)
            {
                Console.WriteLine("Invalid input");
                return;
            }

            List<int> factors = GetPrimeFactors(number);
            Console.WriteLine(number + " -> [" + string.Join(", ", factors) + "]");
        }
    }

    // Read the next integer token, regardless of spaces or line breaks.
    static bool TryReadInt(out int value)
    {
        while (tokens.Count == 0)
        {
            string? line = Console.ReadLine();

            if (line == null)
            {
                value = 0;
                return false;
            }

            string[] parts = line.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            for (int i = 0; i < parts.Length; i++)
            {
                tokens.Enqueue(parts[i]);
            }
        }

        return int.TryParse(tokens.Dequeue(), out value);
    }

    static List<int> GetPrimeFactors(int number)
    {
        List<int> factors = new List<int>();

        for (int divisor = 2; divisor <= number / divisor; divisor++)
        {
            while (number % divisor == 0)
            {
                factors.Add(divisor);
                number = number / divisor;
            }
        }

        // If a value greater than 1 remains, it is prime.
        if (number > 1)
        {
            factors.Add(number);
        }

        return factors;
    }
}

// Time per query: O(sqrt(number)) in the worst case.
// Space per query: O(number of prime factors).
