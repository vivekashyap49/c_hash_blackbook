// Q03 - Asteroid Collision
// Input: n, followed by n non-zero integers.
// Positive moves right; negative moves left.
// Output: Asteroids remaining after all collisions, in their original order.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (tokens.Length == 0 || !int.TryParse(tokens[index++], out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (tokens.Length - index < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        List<int> survivors = new List<int>();

        for (int i = 0; i < n; i++)
        {
            int asteroid;
            if (!int.TryParse(tokens[index++], out asteroid) || asteroid == 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            bool destroyed = false;

            // A collision is possible only when the previous asteroid moves
            // right (positive) and the current asteroid moves left (negative).
            while (!destroyed &&
                   asteroid < 0 &&
                   survivors.Count > 0 &&
                   survivors[survivors.Count - 1] > 0)
            {
                int previous = survivors[survivors.Count - 1];
                long currentSize = -(long)asteroid;

                if (previous < currentSize)
                {
                    // The previous asteroid is smaller, so it is destroyed.
                    survivors.RemoveAt(survivors.Count - 1);
                }
                else if (previous == currentSize)
                {
                    // Both asteroids have the same size; both are destroyed.
                    survivors.RemoveAt(survivors.Count - 1);
                    destroyed = true;
                }
                else
                {
                    // The previous asteroid is larger; current asteroid dies.
                    destroyed = true;
                }
            }

            if (!destroyed)
                survivors.Add(asteroid);
        }

        Console.WriteLine(string.Join(" ", survivors));

        // Time Complexity: O(n). Each asteroid is added and removed at most once.
        // Extra Space: O(n) for the survivor stack.
    }
}
