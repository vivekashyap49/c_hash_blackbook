// Q03 - First Balloon Color With Odd Frequency
// Input: n, followed by n one-character color tokens.
// Output: First color (in original input order) whose frequency is odd.
// If none exists, print: All are even
//
// Uppercase and lowercase characters are treated as different colors.

using System;
using System.Collections.Generic;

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

        char[] colors = new char[n];
        Dictionary<char, int> frequency = new Dictionary<char, int>();

        for (int i = 0; i < n; i++)
        {
            string token = (index < tokens.Length ? tokens[index++] : "");

            if (token.Length != 1)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            colors[i] = token[0];

            if (frequency.ContainsKey(colors[i]))
                frequency[colors[i]]++;
            else
                frequency.Add(colors[i], 1);
        }

        for (int i = 0; i < n; i++)
        {
            if (frequency[colors[i]] % 2 != 0)
            {
                Console.WriteLine(colors[i]);
                return;
            }
        }

        Console.WriteLine("All are even");

        // Time Complexity: O(n) average
        // Extra Space: O(k), where k is the number of different colors.
    }
}
