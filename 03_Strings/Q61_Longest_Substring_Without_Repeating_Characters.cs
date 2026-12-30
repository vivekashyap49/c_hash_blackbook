using System;
using System.Collections.Generic;

// Find the longest substring with no repeated character.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        Dictionary<char, int> last = new Dictionary<char, int>();

        int left = 0;
        int max = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char ch = s[right];

            if (last.ContainsKey(ch) && last[ch] >= left)
                left = last[ch] + 1;

            last[ch] = right;
            max = Math.Max(max, right - left + 1);
        }

        Console.WriteLine(max);
    }
}

// Time: O(n) average; space: O(k) for distinct characters.
