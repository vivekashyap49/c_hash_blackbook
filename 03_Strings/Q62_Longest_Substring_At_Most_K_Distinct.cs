// Q62 - Longest Substring With At Most K Distinct Characters
// Input:
// First line: string s.
// Second line: integer k.
// Output: Length of the longest substring containing at most k distinct characters.
//
// We expand the right side of a sliding window.
// If the window has more than k distinct characters, move the left side forward.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();

        if (s == null)
            s = "";

        int k;

        if (!int.TryParse(Console.ReadLine(), out k))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (k <= 0 || s.Length == 0)
        {
            Console.WriteLine(0);
            return;
        }

        Dictionary<char, int> frequency = new Dictionary<char, int>();

        int left = 0;
        int maximumLength = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char currentCharacter = s[right];

            // Add the new character to the current window.
            if (frequency.ContainsKey(currentCharacter))
                frequency[currentCharacter]++;
            else
                frequency.Add(currentCharacter, 1);

            // Shrink the window until it contains at most k distinct characters.
            while (frequency.Count > k)
            {
                char leftCharacter = s[left];
                frequency[leftCharacter]--;

                if (frequency[leftCharacter] == 0)
                    frequency.Remove(leftCharacter);

                left++;
            }

            int currentLength = right - left + 1;

            if (currentLength > maximumLength)
                maximumLength = currentLength;
        }

        Console.WriteLine(maximumLength);

        // Time Complexity: O(n) average
        // Extra Space: O(k) for the character-frequency table.
    }
}
