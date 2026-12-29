// Q03 - First Balloon Color With Odd Frequency
// Input: n, followed by n one-character color tokens.
// Output: First color (in original input order) whose frequency is odd.
// If none exists, print: All are even
//
// Uppercase and lowercase characters are treated as different colors.

using System;
using System.Collections.Generic;

class Program
{
    static string[] tokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= tokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                return "";

            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        return tokens[tokenIndex++];
    }

    static void Main()
    {
        int n;
        if (!int.TryParse(ReadToken(), out n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        char[] colors = new char[n];
        Dictionary<char, int> frequency = new Dictionary<char, int>();

        for (int i = 0; i < n; i++)
        {
            string token = ReadToken();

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
