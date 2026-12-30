using System;

// Input: n followed by n integers. Count record-high values.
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

        int max = int.MinValue;
        int count = 0;

        for (int i = 1; i <= n; i++)
        {
            int value = int.Parse(input[i]);

            if (i == 1 || value > max)
            {
                count++;
                max = value;
            }
        }

        Console.WriteLine(count);
    }
}

// Time: O(n); extra algorithm space: O(1).
