// Q57 - Isomorphic Strings
// Input:
// First line: string s.
// Second line: string t.
// Output: true if the strings are isomorphic; otherwise false.
//
// Each character in s must always map to the same character in t.
// Two different characters in s cannot map to the same character in t.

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

        Dictionary<char, char> forwardMap = new Dictionary<char, char>();
        Dictionary<char, char> reverseMap = new Dictionary<char, char>();
        bool isIsomorphic = true;

        for (int i = 0; i < s.Length; i++)
        {
            char firstCharacter = s[i];
            char secondCharacter = t[i];

            // Check whether this character from s was mapped before.
            if (forwardMap.ContainsKey(firstCharacter))
            {
                if (forwardMap[firstCharacter] != secondCharacter)
                {
                    isIsomorphic = false;
                    break;
                }
            }
            else
            {
                forwardMap.Add(firstCharacter, secondCharacter);
            }

            // Check the reverse mapping to prevent two characters mapping to one.
            if (reverseMap.ContainsKey(secondCharacter))
            {
                if (reverseMap[secondCharacter] != firstCharacter)
                {
                    isIsomorphic = false;
                    break;
                }
            }
            else
            {
                reverseMap.Add(secondCharacter, firstCharacter);
            }
        }

        Console.WriteLine(isIsomorphic ? "true" : "false");

        // Time Complexity: O(n) average
        // Extra Space: O(n) for the character mappings.
    }
}
