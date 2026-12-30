using System;
using System.Collections.Generic;

// Input: uppercase A-Z string. Count substrings that can form a palindrome.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        Dictionary<int, long> freq = new Dictionary<int, long>();

        freq[0] = 1;
        int mask = 0;
        long count = 0;

        foreach (char ch in s)
        {
            if (ch < 'A' || ch > 'Z')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            // Each bit records whether a character count is odd.
            mask ^= 1 << (ch - 'A');

            if (freq.ContainsKey(mask))
                count += freq[mask];

            // At most one character may have odd frequency.
            for (int j = 0; j < 26; j++)
            {
                int other = mask ^ (1 << j);

                if (freq.ContainsKey(other))
                    count += freq[other];
            }

            if (freq.ContainsKey(mask))
                freq[mask]++;
            else
                freq[mask] = 1;
        }

        Console.WriteLine(count);
    }
}

// Time: O(26*n) average; space: O(n).
