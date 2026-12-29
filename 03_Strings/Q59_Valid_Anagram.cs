// Q59 - Valid Anagram
// Input:
// First line: string s.
// Second line: string t.
// Output: true if t is an anagram of s; otherwise false.
//
// Anagrams contain exactly the same characters with the same frequencies.
// This solution is case-sensitive.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        string t = Console.ReadLine();

        if (s == null)
            s = "";

        if (t == null)
            t = "";

        if (s.Length != t.Length)
        {
            Console.WriteLine("false");
            return;
        }

        Dictionary<char, int> frequency = new Dictionary<char, int>();

        // Count every character in the first string.
        for (int i = 0; i < s.Length; i++)
        {
            char character = s[i];

            if (frequency.ContainsKey(character))
                frequency[character]++;
            else
                frequency.Add(character, 1);
        }

        // Use the second string to reduce those character counts.
        for (int i = 0; i < t.Length; i++)
        {
            char character = t[i];

            if (!frequency.ContainsKey(character))
            {
                Console.WriteLine("false");
                return;
            }

            frequency[character]--;

            if (frequency[character] == 0)
                frequency.Remove(character);
        }

        Console.WriteLine(frequency.Count == 0 ? "true" : "false");

        // Time Complexity: O(n) average
        // Extra Space: O(k), where k is the number of distinct characters.
    }
}
