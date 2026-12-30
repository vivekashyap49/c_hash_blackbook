using System;
using System.Collections.Generic;

// Print prime factors of each query number.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);

        if (n < 0)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        for (int i = 1; i <= n; i++)
        {
            int number = int.Parse(input[i]);
            if (number < 1)
            {
                Console.WriteLine("Invalid input");
                return;
            }

            int num = number;
            List<int> factors = new List<int>();

            for (int d = 2; d <= num / d; d++)
            {
                while (num % d == 0)
                {
                    factors.Add(d);
                    num /= d;
                }
            }

            if (num > 1)
                factors.Add(num);

            Console.WriteLine(number + " -> [" + string.Join(", ", factors) + "]");
        }
    }
}

// Time: O(sqrt(number)) per query; space for input and factors.
