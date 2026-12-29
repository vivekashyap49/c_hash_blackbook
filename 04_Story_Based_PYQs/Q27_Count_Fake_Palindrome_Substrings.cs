// Q27 - Count Fake-Palindrome Substrings
// Input: One uppercase string containing only A-Z.
// Output: Number of substrings whose characters can be rearranged into a palindrome.
//
// A string can be rearranged into a palindrome when at most one character
// has an odd frequency.
//
// We use a 26-bit mask to store which character frequencies are odd.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (input == null)
            input = "";

        Dictionary<int, long> previousMasks = new Dictionary<int, long>();

        // Before reading any characters, every frequency is even.
        previousMasks[0] = 1;

        int mask = 0;
        long answer = 0;

        for (int i = 0; i < input.Length; i++)
        {
            char current = input[i];

            if (current < 'A' || current > 'Z')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            int bit = current - 'A';

            // Toggle this character's parity.
            mask = mask ^ (1 << bit);

            // Case 1: all character counts are even.
            if (previousMasks.ContainsKey(mask))
                answer += previousMasks[mask];

            // Case 2: exactly one character has an odd count.
            for (int j = 0; j < 26; j++)
            {
                int otherMask = mask ^ (1 << j);

                if (previousMasks.ContainsKey(otherMask))
                    answer += previousMasks[otherMask];
            }

            // Save this prefix mask for future substrings.
            if (previousMasks.ContainsKey(mask))
                previousMasks[mask]++;
            else
                previousMasks.Add(mask, 1);
        }

        Console.WriteLine(answer);

        // Time Complexity: O(26 * n), which is efficient for n <= 200,000.
        // Extra Space: O(n) for the prefix-mask frequency dictionary.
    }
}
