using System;
using System.Collections.Generic;

// Input: n followed by n single-character color tokens.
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

        char[] colors = new char[n];
        Dictionary<char, int> freq = new Dictionary<char, int>();

        for (int i = 0; i < n; i++)
        {
            if (input[i + 1].Length != 1)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            char ch = input[i + 1][0];
            colors[i] = ch;

            if (freq.ContainsKey(ch))
                freq[ch]++;
            else
                freq[ch] = 1;
        }

        foreach (char ch in colors)
        {
            if (freq[ch] % 2 != 0)
            {
                Console.WriteLine(ch);
                return;
            }
        }

        Console.WriteLine("All are even");
    }
}

// Time: O(n) average; space: O(n).
