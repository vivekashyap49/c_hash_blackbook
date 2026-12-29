// Q08 - Sort One Array According to Another Array
// Input:
// n
// n integers of array a
// n single-character tokens of array b
// Output: Characters of b in ascending order of their corresponding a values.
// As required by the Blackbook, print a space after every character and no newline.
//
// If two values in a are equal, their original character order is preserved.

using System;

class Program
{
    static string[] tokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= tokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                return "";

            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        return tokens[tokenIndex++];
    }

    static void Main()
    {
        int n;
        if (!int.TryParse(ReadToken(), out n) || n < 0)
        {
            Console.Write("INVALID INPUT");
            return;
        }

        int[] a = new int[n];
        char[] b = new char[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(ReadToken(), out a[i]))
            {
                Console.Write("INVALID INPUT");
                return;
            }
        }

        for (int i = 0; i < n; i++)
        {
            string token = ReadToken();

            if (token.Length != 1)
            {
                Console.Write("INVALID INPUT");
                return;
            }

            b[i] = token[0];
        }

        // Stable insertion sort: move each (a[i], b[i]) pair together.
        for (int i = 1; i < n; i++)
        {
            int keyValue = a[i];
            char keyCharacter = b[i];
            int j = i - 1;

            while (j >= 0 && a[j] > keyValue)
            {
                a[j + 1] = a[j];
                b[j + 1] = b[j];
                j--;
            }

            a[j + 1] = keyValue;
            b[j + 1] = keyCharacter;
        }

        for (int i = 0; i < n; i++)
            Console.Write(b[i] + " ");

        // Time Complexity: O(n^2) for insertion sort.
        // Extra Space: O(n) for the input arrays; sorting itself uses O(1).
    }
}
