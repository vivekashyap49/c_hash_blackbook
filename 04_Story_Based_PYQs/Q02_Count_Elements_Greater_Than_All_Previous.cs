// Q02 - Count Elements Greater Than All Previous Elements
// Input: n, followed by n integers.
// Output: Number of record-high elements.
// The first array element is always counted.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;

        if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out int n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int count = 0;
        int maximumSoFar = int.MinValue;

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out int value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (i == 0 || value > maximumSoFar)
            {
                count++;
                maximumSoFar = value;
            }
        }

        Console.WriteLine(count);

        // Time Complexity: O(n)
        // Extra Space: O(1) algorithm space, excluding input tokens.
    }
}
