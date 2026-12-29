// Q23 - Check Whether an Array Is Special
// Input: n, followed by n integers.
// Output: true if every adjacent pair has different parity; otherwise false.
//
// Even and odd values must alternate.
// A one-element array is special because it has no adjacent pair to violate the rule.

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

        if (!int.TryParse(ReadToken(), out n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int previous;
        if (!int.TryParse(ReadToken(), out previous))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        bool isSpecial = true;

        for (int i = 1; i < n; i++)
        {
            int current;

            if (!int.TryParse(ReadToken(), out current))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            bool previousIsEven = previous % 2 == 0;
            bool currentIsEven = current % 2 == 0;

            if (previousIsEven == currentIsEven)
                isSpecial = false;

            previous = current;
        }

        Console.WriteLine(isSpecial ? "true" : "false");

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
