// Q07 - String Encryption Using a Key Character
// Blackbook: 2026 Batch Latest Questions, Question 7.
//
// The selected key character determines the key:
// A = 1, B = 2, ..., Z = 26.
//
// For every plaintext character:
// encrypted value = alphabetical position + key.
//
// Input (one item per line):
// n
// List of n characters (e.g. A U T Y or AUTY)
// Selected key character
// Plaintext string
//
// Output:
// Key: <key>
// Encrypted: <space-separated encrypted values>
//
// Example:
// Input:
// 4
// A U T Y
// T
// CAT
//
// Output:
// Key: 20
// Encrypted: 23 21 40

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int n;

        if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        string charactersLine = Console.ReadLine();
        string selectedLine = Console.ReadLine();
        string plainText = Console.ReadLine();

        if (charactersLine == null ||
            selectedLine == null ||
            plainText == null)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Accept either "A U T Y" or "AUTY".
        string cleanedCharacters = charactersLine
            .Replace("[", "")
            .Replace("]", "")
            .Replace(",", " ");

        string[] characterTokens = cleanedCharacters.Split(
            new char[] { ' ', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        List<char> availableCharacters = new List<char>();

        if (characterTokens.Length == 1 &&
            characterTokens[0].Length == n)
        {
            for (int i = 0; i < n; i++)
                availableCharacters.Add(char.ToUpperInvariant(characterTokens[0][i]));
        }
        else if (characterTokens.Length == n)
        {
            for (int i = 0; i < n; i++)
            {
                if (characterTokens[i].Length != 1)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                availableCharacters.Add(
                    char.ToUpperInvariant(characterTokens[i][0]));
            }
        }
        else
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        string selectedText = selectedLine.Trim();

        if (selectedText.Length != 1)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        char selectedCharacter = char.ToUpperInvariant(selectedText[0]);

        if (selectedCharacter < 'A' || selectedCharacter > 'Z' ||
            !availableCharacters.Contains(selectedCharacter))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        plainText = plainText.Trim().ToUpperInvariant();

        if (plainText.Length == 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int key = selectedCharacter - 'A' + 1;
        List<int> encryptedValues = new List<int>();

        for (int i = 0; i < plainText.Length; i++)
        {
            char letter = plainText[i];

            if (letter < 'A' || letter > 'Z')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            int alphabeticalPosition = letter - 'A' + 1;
            int encryptedValue = alphabeticalPosition + key;

            encryptedValues.Add(encryptedValue);
        }

        Console.WriteLine("Key: " + key);
        Console.WriteLine("Encrypted: " + string.Join(" ", encryptedValues));

        // Time Complexity: O(n + m), where n is the key-list size
        // and m is the plaintext length.
        // Extra Space: O(n + m) for the stored characters and encrypted values.
    }
}
