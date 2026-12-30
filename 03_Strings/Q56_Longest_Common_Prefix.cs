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

        // Compare characters at the same position in every word.
        // Stop at the first mismatch or when any word ends.
        int prefixLength = 0;

        for (int position = 0; position < words[0].Length; position++)
        {
            char expected = words[0][position];
            bool allMatch = true;

            for (int i = 1; i < n; i++)
            {
                if (position >= words[i].Length || words[i][position] != expected)
                {
                    allMatch = false;
                    break;
                }
            }

            if (!allMatch)
                break;

            prefixLength++;
        }

        Console.WriteLine(words[0].Substring(0, prefixLength));

        // Time: O(n * m), where m is the shortest word length plus one.
        // Extra space: O(1) for the scan, excluding input and output.
    }
}
