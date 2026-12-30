using System;

// Input: n followed by n integers; adjacent values must have different parity.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);

        if (n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int prev = int.Parse(input[1]);
        bool special = true;

        for (int i = 2; i <= n; i++)
        {
            int current = int.Parse(input[i]);

            if ((prev % 2 == 0) == (current % 2 == 0))
                special = false;

            prev = current;
        }

        Console.WriteLine(special ? "true" : "false");
    }
}

// Time: O(n); extra algorithm space: O(1).
