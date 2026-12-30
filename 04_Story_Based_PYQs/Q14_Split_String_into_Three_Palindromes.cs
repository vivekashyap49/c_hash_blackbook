using System;

// Input: one lowercase string of length at most 1000.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        int n = s.Length;

        if (n < 3 || n > 1000)
        {
            Console.WriteLine("Impossible");
            return;
        }

        foreach (char ch in s)
        {
            if (ch < 'a' || ch > 'z')
            {
                Console.WriteLine("Impossible");
                return;
            }
        }

        // pal[i,j] is true if s from i through j is a palindrome.
        bool[,] pal = new bool[n, n];

        for (int length = 1; length <= n; length++)
        {
            for (int i = 0; i + length <= n; i++)
            {
                int j = i + length - 1;
                pal[i, j] = s[i] == s[j] && (length <= 2 || pal[i + 1, j - 1]);
            }
        }

        for (int i = 1; i < n - 1; i++)
        {
            if (!pal[0, i - 1])
                continue;

            for (int j = i + 1; j < n; j++)
            {
                if (pal[i, j - 1] && pal[j, n - 1])
                {
                    Console.WriteLine(s.Substring(0, i));
                    Console.WriteLine(s.Substring(i, j - i));
                    Console.WriteLine(s.Substring(j));
                    return;
                }
            }
        }

        Console.WriteLine("Impossible");
    }
}

// Time: O(n^2); space: O(n^2).
