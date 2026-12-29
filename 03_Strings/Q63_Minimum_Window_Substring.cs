// Q63 - Minimum Window Substring
// Input:
// First line: string s.
// Second line: string t.
// Output: The smallest substring of s that contains every character of t,
// including repeated characters. Print an empty line if no such window exists.
//
// Example: s = ADOBECODEBANC, t = ABC -> BANC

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

        if (s.Length == 0 || t.Length == 0 || t.Length > s.Length)
        {
            Console.WriteLine("");
            return;
        }

        Dictionary<char, int> requiredFrequency = new Dictionary<char, int>();

        // Count how many times every character is needed from t.
        for (int i = 0; i < t.Length; i++)
        {
            char character = t[i];

            if (requiredFrequency.ContainsKey(character))
                requiredFrequency[character]++;
            else
                requiredFrequency.Add(character, 1);
        }

        Dictionary<char, int> windowFrequency = new Dictionary<char, int>();

        int requiredCharacters = requiredFrequency.Count;
        int formedCharacters = 0;

        int left = 0;
        int minimumLength = int.MaxValue;
        int minimumStart = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char currentCharacter = s[right];

            // Add the current character to the window.
            if (windowFrequency.ContainsKey(currentCharacter))
                windowFrequency[currentCharacter]++;
            else
                windowFrequency.Add(currentCharacter, 1);

            // A character is fully matched when its window count reaches
            // the required count (including duplicates).
            if (requiredFrequency.ContainsKey(currentCharacter) &&
                windowFrequency[currentCharacter] == requiredFrequency[currentCharacter])
            {
                formedCharacters++;
            }

            // When all required characters are present, try to make
            // the window smaller by moving its left side.
            while (formedCharacters == requiredCharacters)
            {
                int currentLength = right - left + 1;

                if (currentLength < minimumLength)
                {
                    minimumLength = currentLength;
                    minimumStart = left;
                }

                char leftCharacter = s[left];

                if (requiredFrequency.ContainsKey(leftCharacter))
                {
                    windowFrequency[leftCharacter]--;

                    // The window is no longer valid if a required count
                    // drops below the required frequency.
                    if (windowFrequency[leftCharacter] <
                        requiredFrequency[leftCharacter])
                    {
                        formedCharacters--;
                    }

                    if (windowFrequency[leftCharacter] == 0)
                        windowFrequency.Remove(leftCharacter);
                }

                left++;
            }
        }

        if (minimumLength == int.MaxValue)
            Console.WriteLine("");
        else
            Console.WriteLine(s.Substring(minimumStart, minimumLength));

        // Time Complexity: O(n + m) average, where n = s.Length and m = t.Length.
        // Extra Space: O(k), where k is the number of distinct characters.
    }
}
