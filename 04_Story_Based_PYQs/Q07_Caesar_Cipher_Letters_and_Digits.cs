// Q07 - Custom Caesar Cipher (Letters and Digits)
// Input:
// First line: plaintext (spaces are allowed).
// Second line: non-negative integer key.
// Output: Encrypted text.
//
// Letters rotate within A-Z or a-z.
// Digits rotate within 0-9.
// Spaces and punctuation remain unchanged.

using System;

class Program
{
    static void Main()
    {
        string plainText = Console.ReadLine();
        string keyLine = Console.ReadLine();

        if (plainText == null)
            plainText = "";

        long key;

        if (!long.TryParse(keyLine, out key) || key < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int letterShift = (int)(key % 26);
        int digitShift = (int)(key % 10);
        char[] encrypted = plainText.ToCharArray();

        for (int i = 0; i < encrypted.Length; i++)
        {
            char current = encrypted[i];

            if (current >= 'A' && current <= 'Z')
            {
                encrypted[i] = (char)('A' + (current - 'A' + letterShift) % 26);
            }
            else if (current >= 'a' && current <= 'z')
            {
                encrypted[i] = (char)('a' + (current - 'a' + letterShift) % 26);
            }
            else if (current >= '0' && current <= '9')
            {
                encrypted[i] = (char)('0' + (current - '0' + digitShift) % 10);
            }
        }

        Console.WriteLine(new string(encrypted));

        // Time Complexity: O(n)
        // Extra Space: O(n) for the character array.
    }
}
