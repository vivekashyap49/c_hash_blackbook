using System;

// Input: one string. Print the first longest palindromic substring.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        int start = 0;
        int max = 0;

        // Try odd and even palindromes around each center.
        for (int i = 0; i < s.Length; i++)
        {
            for (int type = 0; type <= 1; type++)
            {
                int left = i;
                int right = i + type;

                while (left >= 0 && right < s.Length && s[left] == s[right])
                {
                    int length = right - left + 1;

                    if (length > max)
                    {
                        start = left;
                        max = length;
                    }

                    left--;
                    right++;
                }
            }
        }

        Console.WriteLine(s.Substring(start, max));
    }
}

// Time: O(n^2); extra algorithm space: O(1), excluding output.
