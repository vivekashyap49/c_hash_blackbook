// Q60 - Sort Characters by Frequency
// Input: One line containing the string.
// Output: Unique characters in [character, character, ...] format.
// Sort by decreasing frequency. If frequencies are equal, sort alphabetically.
//
// Example: tree -> [e, r, t]

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (input == null)
            input = "";

        Dictionary<char, int> frequency = new Dictionary<char, int>();

        // Count how many times each character appears.
        for (int i = 0; i < input.Length; i++)
        {
            char character = input[i];

            if (frequency.ContainsKey(character))
                frequency[character]++;
            else
                frequency.Add(character, 1);
        }

        // Copy the unique characters into an array.
        char[] uniqueCharacters = new char[frequency.Count];
        int index = 0;

        foreach (char character in frequency.Keys)
        {
            uniqueCharacters[index] = character;
            index++;
        }

        // Sort the characters:
        // 1. Higher frequency comes first.
        // 2. If frequencies are equal, smaller character comes first.
        for (int i = 0; i < uniqueCharacters.Length; i++)
        {
            for (int j = i + 1; j < uniqueCharacters.Length; j++)
            {
                char firstCharacter = uniqueCharacters[i];
                char secondCharacter = uniqueCharacters[j];

                bool shouldSwap = false;

                if (frequency[secondCharacter] > frequency[firstCharacter])
                {
                    shouldSwap = true;
                }
                else if (frequency[secondCharacter] == frequency[firstCharacter] &&
                         secondCharacter < firstCharacter)
                {
                    shouldSwap = true;
                }

                if (shouldSwap)
                {
                    char temporary = uniqueCharacters[i];
                    uniqueCharacters[i] = uniqueCharacters[j];
                    uniqueCharacters[j] = temporary;
                }
            }
        }

        Console.WriteLine("[" + string.Join(", ", uniqueCharacters) + "]");

        // Time Complexity: O(n + k * k), where k is the number of unique characters.
        // Extra Space: O(k) for the frequency table and result array.
    }
}
