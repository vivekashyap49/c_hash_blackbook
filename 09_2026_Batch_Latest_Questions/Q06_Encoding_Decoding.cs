using System;

// Encode a single English word or decode whitespace-separated numeric tokens.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        bool letters = input.Length == 1;

        foreach (char ch in input[0])
        {
            if (!((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z')))
                letters = false;
        }

        if (letters)
        {
            string word = input[0].ToLowerInvariant();
            string[] answer = new string[word.Length];

            for (int i = 0; i < word.Length; i++)
            {
                int pos = word[i] - 'a' + 1;

                // Prefix digit 2, except for the last letter.
                if (i == word.Length - 1)
                    answer[i] = pos.ToString();
                else
                    answer[i] = "2" + pos;
            }

            Console.WriteLine(string.Join(" ", answer));
        }
        else
        {
            char[] answer = new char[input.Length];

            for (int i = 0; i < input.Length; i++)
            {
                string token = input[i];

                foreach (char ch in token)
                {
                    if (ch < '0' || ch > '9')
                    {
                        Console.WriteLine("INVALID INPUT");
                        return;
                    }
                }

                if (i != input.Length - 1)
                {
                    if (token.Length < 2 || token[0] != '2')
                    {
                        Console.WriteLine("INVALID INPUT");
                        return;
                    }

                    token = token.Substring(1);
                }

                if (!int.TryParse(token, out int pos) || pos < 1 || pos > 26)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                answer[i] = (char)('a' + pos - 1);
            }

            Console.WriteLine(new string(answer));
        }
    }
}

// Time: O(n) in input characters; space: O(n).
