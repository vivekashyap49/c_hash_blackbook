// Q64 - Number of Substrings Containing All Three Characters
// Input: One line containing a string made only of 'a', 'b' and 'c'.
// Output: Number of substrings that contain at least one a, one b and one c.
//
// We remember the most recent position of a, b and c.
// At each index, all starting positions up to the earliest of these
// three positions create valid substrings ending at the current index.

using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();

        if (s == null)
            s = "";

        int lastA = -1;
        int lastB = -1;
        int lastC = -1;

        long totalSubstrings = 0;

        for (int i = 0; i < s.Length; i++)
        {
            char currentCharacter = s[i];

            if (currentCharacter == 'a')
            {
                lastA = i;
            }
            else if (currentCharacter == 'b')
            {
                lastB = i;
            }
            else if (currentCharacter == 'c')
            {
                lastC = i;
            }
            else
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            // If any character has not appeared yet, no valid substring
            // can end at this position.
            int earliestLastPosition = Math.Min(lastA, Math.Min(lastB, lastC));

            if (earliestLastPosition != -1)
                totalSubstrings = totalSubstrings + earliestLastPosition + 1;
        }

        Console.WriteLine(totalSubstrings);

        // long is used because the answer can be larger than an int.
        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
