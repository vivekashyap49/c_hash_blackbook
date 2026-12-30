using System;
using System.Collections.Generic;

// Input: n, n nonzero integers. Print surviving asteroids in order.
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

        List<int> list = new List<int>();

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[i + 1], out int x) || x == 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            bool alive = true;

            // Only right-moving and left-moving asteroids can collide.
            while (alive && x < 0 && list.Count > 0 &&
                   list[list.Count - 1] > 0)
            {
                int top = list[list.Count - 1];
                long size = -(long)x;

                if (top < size)
                    list.RemoveAt(list.Count - 1);
                else if (top == size)
                {
                    list.RemoveAt(list.Count - 1);
                    alive = false;
                }
                else
                    alive = false;
            }

            if (alive)
                list.Add(x);
        }

        Console.WriteLine(string.Join(" ", list));
    }
}

// Time: O(n); space: O(n).
