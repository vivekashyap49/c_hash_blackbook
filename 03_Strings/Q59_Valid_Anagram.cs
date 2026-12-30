using System;
using System.Collections.Generic;

// Read two strings and check if their character frequencies match.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        string t = Console.ReadLine() ?? "";

        if (s.Length != t.Length)
        {
            Console.WriteLine("false");
            return;
        }

        Dictionary<char, int> freq = new Dictionary<char, int>();

        foreach (char ch in s)
        {
            if (freq.ContainsKey(ch))
                freq[ch]++;
            else
                freq[ch] = 1;
        }

        foreach (char ch in t)
        {
            if (!freq.ContainsKey(ch) || freq[ch] == 0)
            {
                Console.WriteLine("false");
                return;
            }

            freq[ch]--;
        }

        Console.WriteLine("true");
    }
}

// Time: O(n) average; space: O(k) for distinct characters.
