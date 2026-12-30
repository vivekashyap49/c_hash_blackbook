using System;
using System.Collections.Generic;

// Read two strings on separate lines; check one-to-one character mapping.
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

        Dictionary<char, char> map1 = new Dictionary<char, char>();
        Dictionary<char, char> map2 = new Dictionary<char, char>();

        for (int i = 0; i < s.Length; i++)
        {
            char a = s[i];
            char b = t[i];

            if ((map1.ContainsKey(a) && map1[a] != b) ||
                (map2.ContainsKey(b) && map2[b] != a))
            {
                Console.WriteLine("false");
                return;
            }

            map1[a] = b;
            map2[b] = a;
        }

        Console.WriteLine("true");
    }
}

// Time: O(n) average; space: O(k) for distinct characters.
