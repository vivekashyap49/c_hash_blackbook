// Q06 - Encoding and Decoding
// Blackbook: 2026 Batch Latest Questions, Question 6.
//
// Encoding rule shown by the Blackbook example:
// Every letter except the last is encoded by putting digit '2'
// before its alphabetical position.
// The last letter is encoded using its alphabetical position only.
//
// Example:
// hello -> 28 25 212 212 15
//
// Decoding removes the first '2' from every token except the last.
//
// Input mode is detected automatically:
// - A single alphabetic word: encode it.
// - Space-separated numeric tokens: decode them.
//
// Decoding returns lowercase letters because the numeric format
// does not preserve the original letter case.

using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        string input = Console.In.ReadToEnd().Trim();

        if (input.Length == 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        string[] tokens = input.Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        bool allLetters = tokens.Length == 1;
        bool allNumbers = true;

        for (int i = 0; i < input.Length; i++)
        {
            if (!char.IsWhiteSpace(input[i]) &&
                !IsEnglishLetter(input[i]))
            {
                allLetters = false;
            }

            if (!char.IsWhiteSpace(input[i]) &&
                (input[i] < '0' || input[i] > '9'))
            {
                allNumbers = false;
            }
        }

        if (allLetters)
        {
            Encode(tokens[0]);
        }
        else if (allNumbers)
        {
            Decode(tokens);
        }
        else
        {
            Console.WriteLine("INVALID INPUT");
        }
    }

    static void Encode(string word)
    {
        List<string> encodedValues = new List<string>();

        for (int i = 0; i < word.Length; i++)
        {
            char letter = char.ToLowerInvariant(word[i]);
            int position = letter - 'a' + 1;

            if (i == word.Length - 1)
            {
                // The last letter is not prefixed with digit 2.
                encodedValues.Add(position.ToString());
            }
            else
            {
                // Prefix the alphabetical position with the character '2'.
                encodedValues.Add("2" + position);
            }
        }

        Console.WriteLine(string.Join(" ", encodedValues));
    }

    static void Decode(string[] encodedValues)
    {
        StringBuilder decodedWord = new StringBuilder();

        for (int i = 0; i < encodedValues.Length; i++)
        {
            string token = encodedValues[i];
            string positionText;

            if (i == encodedValues.Length - 1)
            {
                // The last token is the alphabetical position itself.
                positionText = token;
            }
            else
            {
                // Every earlier token must start with the prefix '2'.
                if (token.Length < 2 || token[0] != '2')
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                positionText = token.Substring(1);
            }

            int position;

            if (!int.TryParse(positionText, out position) ||
                position < 1 || position > 26)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            char letter = (char)('a' + position - 1);
            decodedWord.Append(letter);
        }

        Console.WriteLine(decodedWord.ToString());
    }

    static bool IsEnglishLetter(char ch)
    {
        return (ch >= 'A' && ch <= 'Z') ||
               (ch >= 'a' && ch <= 'z');
    }
}
