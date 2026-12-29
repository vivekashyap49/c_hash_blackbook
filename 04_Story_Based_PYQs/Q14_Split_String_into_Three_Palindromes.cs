// Q14 - Split a String Into Exactly Three Palindromes
// Input: One lowercase string.
// Output: Three palindromic substrings, one per line.
// If no valid split exists, print Impossible.
//
// We try the shortest possible first palindrome.
// For that first split, we try the shortest possible second palindrome.
// This follows the left-to-right rule in the Blackbook.

using System;

class Program
{
    static void Main()
    {
        string word = Console.ReadLine();

        if (word == null)
            word = "";

        int n = word.Length;

        if (n < 3 || n > 1000)
        {
            Console.WriteLine("Impossible");
            return;
        }

        for (int i = 0; i < n; i++)
        {
            if (word[i] < 'a' || word[i] > 'z')
            {
                Console.WriteLine("Impossible");
                return;
            }
        }

        // palindrome[left, right] tells whether word[left..right] is a palindrome.
        bool[,] palindrome = new bool[n, n];

        for (int length = 1; length <= n; length++)
        {
            for (int left = 0; left + length <= n; left++)
            {
                int right = left + length - 1;

                if (word[left] == word[right] &&
                    (length <= 2 || palindrome[left + 1, right - 1]))
                {
                    palindrome[left, right] = true;
                }
            }
        }

        // i is the end position (exclusive) of the first substring.
        for (int i = 1; i <= n - 2; i++)
        {
            if (!palindrome[0, i - 1])
                continue;

            // j is the end position (exclusive) of the second substring.
            for (int j = i + 1; j <= n - 1; j++)
            {
                if (palindrome[i, j - 1] && palindrome[j, n - 1])
                {
                    Console.WriteLine(word.Substring(0, i));
                    Console.WriteLine(word.Substring(i, j - i));
                    Console.WriteLine(word.Substring(j));
                    return;
                }
            }
        }

        Console.WriteLine("Impossible");

        // Time Complexity: O(n^2) to build the palindrome table and search splits.
        // Extra Space: O(n^2) for the palindrome table.
    }
}
