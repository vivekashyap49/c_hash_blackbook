// Q56 - Longest Common Prefix
// Input:
// First line: n, the number of strings.
// Next n tokens: the strings.
// Output: The longest prefix common to every string, or an empty line.
//
// The strings are read as tokens, so they can be separated by spaces or new lines.

using System;

class Program
{
    static string[] inputTokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= inputTokens.Length)
        {
            string line = Console.ReadLine();

            if (line == null)
                return "";

            inputTokens = line.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            tokenIndex = 0;
        }

        string value = inputTokens[tokenIndex];
        tokenIndex++;
        return value;
    }

    static void Main()
    {
        int n;

        if (!int.TryParse(ReadToken(), out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (n == 0)
        {
            Console.WriteLine("");
            return;
        }

        string[] words = new string[n];

        for (int i = 0; i < n; i++)
            words[i] = ReadToken();

        string prefix = words[0];

        // Compare the current prefix with each remaining word.
        for (int i = 1; i < n; i++)
        {
            while (prefix.Length > 0 &&
                   words[i].IndexOf(prefix, StringComparison.Ordinal) != 0)
            {
                // Remove the last character until the prefix matches.
                prefix = prefix.Substring(0, prefix.Length - 1);
            }

            if (prefix.Length == 0)
                break;
        }

        Console.WriteLine(prefix);

        // Time Complexity: O(n * m + m * m) in the worst case, including prefix copies.
        // Extra Space: O(n * m) for storing the input strings.
    }
}
