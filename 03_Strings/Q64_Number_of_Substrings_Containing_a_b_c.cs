using System;

// Count substrings containing a, b and c; input contains only these characters.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";

        int a = -1;
        int b = -1;
        int c = -1;
        long count = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == 'a')
                a = i;
            else if (s[i] == 'b')
                b = i;
            else if (s[i] == 'c')
                c = i;
            else
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            // Any start at or before the earliest last position is valid.
            count += Math.Min(a, Math.Min(b, c)) + 1;
        }

        Console.WriteLine(count);
    }
}

// Time: O(n); extra space: O(1).
