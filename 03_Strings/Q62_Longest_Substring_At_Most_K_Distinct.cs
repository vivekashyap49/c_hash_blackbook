using System;
using System.Collections.Generic;

// Read a string and k; find the longest substring with at most k distinct characters.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        int k = int.Parse(Console.ReadLine());

        if (k <= 0)
        {
            Console.WriteLine(0);
            return;
        }

        Dictionary<char, int> freq = new Dictionary<char, int>();
        int left = 0;
        int max = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char ch = s[right];

            if (freq.ContainsKey(ch))
                freq[ch]++;
            else
                freq[ch] = 1;

            while (freq.Count > k)
            {
                char old = s[left];
                freq[old]--;

                if (freq[old] == 0)
                    freq.Remove(old);

                left++;
            }

            max = Math.Max(max, right - left + 1);
        }

        Console.WriteLine(max);
    }
}

// Time: O(n) average; space: O(k) for positive k.
