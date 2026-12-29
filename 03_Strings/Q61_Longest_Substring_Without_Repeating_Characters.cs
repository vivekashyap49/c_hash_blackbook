// Q61 - Longest Substring Without Repeating Characters
// Input: One line containing the string.
// Output: Length of the longest substring that has no repeated characters.
//
// A substring must be continuous. We use a sliding window and remember
// the most recent index of every character.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (input == null)
            input = "";

        Dictionary<char, int> lastSeenIndex = new Dictionary<char, int>();

        int left = 0;
        int maximumLength = 0;

        for (int right = 0; right < input.Length; right++)
        {
            char currentCharacter = input[right];

            // If this character is already inside the current window,
            // move the left side just after its previous occurrence.
            if (lastSeenIndex.ContainsKey(currentCharacter) &&
                lastSeenIndex[currentCharacter] >= left)
            {
                left = lastSeenIndex[currentCharacter] + 1;
            }

            // Update the most recent position of this character.
            lastSeenIndex[currentCharacter] = right;

            int currentLength = right - left + 1;

            if (currentLength > maximumLength)
                maximumLength = currentLength;
        }

        Console.WriteLine(maximumLength);

        // Time Complexity: O(n) average
        // Extra Space: O(k), where k is the number of distinct characters.
    }
}
