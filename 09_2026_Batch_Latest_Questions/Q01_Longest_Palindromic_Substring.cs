// Q01 - Longest Palindromic Substring
// Blackbook: 2026 Batch Latest Questions, Question 1.
//
// Input: A single string.
// Output: The longest substring that reads the same forward and backward.
//
// Example:
// Input:
// babad
// Output:
// bab
//
// "aba" is also a valid longest answer for this example.

using System;

class Program
{
    static void Main()
    {
        string text = Console.ReadLine();

        if (text == null)
            text = "";

        if (text.Length == 0)
        {
            Console.WriteLine("");
            return;
        }

        int bestStart = 0;
        int bestLength = 0;

        // A palindrome can have one middle character (odd length)
        // or a gap between two middle characters (even length).
        for (int center = 0; center < text.Length; center++)
        {
            ExpandAroundCenter(text, center, center,
                ref bestStart, ref bestLength);

            ExpandAroundCenter(text, center, center + 1,
                ref bestStart, ref bestLength);
        }

        Console.WriteLine(text.Substring(bestStart, bestLength));

        // Time Complexity: O(n * n), because each center can expand O(n) times.
        // Extra Space: O(1), excluding the returned substring.
    }

    static void ExpandAroundCenter(
        string text,
        int left,
        int right,
        ref int bestStart,
        ref int bestLength)
    {
        while (left >= 0 &&
               right < text.Length &&
               text[left] == text[right])
        {
            left--;
            right++;
        }

        // The last matching range is from left + 1 to right - 1.
        int currentLength = right - left - 1;

        if (currentLength > bestLength)
        {
            bestLength = currentLength;
            bestStart = left + 1;
        }
    }
}
