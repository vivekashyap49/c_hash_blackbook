using System;
using System.Collections.Generic;

// Read s and t; find the smallest substring of s containing every character of t.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        string t = Console.ReadLine() ?? "";

        if (t.Length == 0 || t.Length > s.Length)
        {
            Console.WriteLine("");
            return;
        }

        Dictionary<char, int> need = new Dictionary<char, int>();
        Dictionary<char, int> window = new Dictionary<char, int>();

        foreach (char ch in t)
        {
            if (need.ContainsKey(ch))
                need[ch]++;
            else
                need[ch] = 1;
        }

        int left = 0;
        int matched = 0;
        int start = 0;
        int min = int.MaxValue;

        for (int right = 0; right < s.Length; right++)
        {
            char ch = s[right];

            if (need.ContainsKey(ch))
            {
                if (window.ContainsKey(ch))
                    window[ch]++;
                else
                    window[ch] = 1;

                if (window[ch] == need[ch])
                    matched++;
            }

            // Shrink the window while every required count is satisfied.
            while (matched == need.Count)
            {
                int length = right - left + 1;

                if (length < min)
                {
                    min = length;
                    start = left;
                }

                char old = s[left];

                if (need.ContainsKey(old))
                {
                    window[old]--;

                    if (window[old] < need[old])
                        matched--;
                }

                left++;
            }
        }

        Console.WriteLine(min == int.MaxValue ? "" : s.Substring(start, min));
    }
}

// Time: O(n + m) average; space: O(k) for distinct characters in t.
