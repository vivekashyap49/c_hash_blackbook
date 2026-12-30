using System;

// Input: n, then n bills of 5, 10 or 20. Each lemonade costs 5.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0 || !int.TryParse(input[0], out int n) ||
            n < 0 || input.Length - 1 < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int five = 0;
        int ten = 0;

        for (int i = 1; i <= n; i++)
        {
            if (!int.TryParse(input[i], out int bill))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (bill == 5)
                five++;
            else if (bill == 10)
            {
                if (five == 0)
                {
                    Console.WriteLine("false");
                    return;
                }

                five--;
                ten++;
            }
            else if (bill == 20)
            {
                // Prefer a ten and a five over three fives.
                if (ten > 0 && five > 0)
                {
                    ten--;
                    five--;
                }
                else if (five >= 3)
                    five -= 3;
                else
                {
                    Console.WriteLine("false");
                    return;
                }
            }
            else
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        Console.WriteLine("true");
    }
}

// Time: O(n); extra algorithm space: O(1).
