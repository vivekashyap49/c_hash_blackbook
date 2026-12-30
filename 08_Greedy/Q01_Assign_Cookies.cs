using System;

// Input: n m, n greed factors, m cookie sizes.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length < 2 || !int.TryParse(input[0], out int n) ||
            !int.TryParse(input[1], out int m) ||
            n < 0 || m < 0 || input.Length - 2 < (long)n + m)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] greed = new int[n];
        int[] cookies = new int[m];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[i + 2], out greed[i]) || greed[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        for (int i = 0; i < m; i++)
        {
            if (!int.TryParse(input[n + i + 2], out cookies[i]) || cookies[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        Array.Sort(greed);
        Array.Sort(cookies);

        int child = 0;

        // Give the smallest suitable cookie to the next child.
        for (int i = 0; i < m && child < n; i++)
        {
            if (cookies[i] >= greed[child])
                child++;
        }

        Console.WriteLine(child);
    }
}

// Time: O(n log n + m log m); space: O(n+m) for input arrays.
