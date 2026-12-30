using System;

// Input: n x (1-based). Count distinct neighbors other than x.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length < 2 || !int.TryParse(input[0], out int n) ||
            !int.TryParse(input[1], out int x) || n <= 0 || x < 1 || x > n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Console.WriteLine(Math.Min(2, n - 1));
    }
}

// Time and extra algorithm space: O(1).
