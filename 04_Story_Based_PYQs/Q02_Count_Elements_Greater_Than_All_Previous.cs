// Q02 - Count Elements Greater Than All Previous Elements
// Input: n, followed by n integers.
// Output: Number of record-high elements.
// The first array element is always counted.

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

        int count = 0;
        int maximumSoFar = int.MinValue;

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!int.TryParse(ReadToken(), out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (i == 0 || value > maximumSoFar)
            {
                count++;
                maximumSoFar = value;
            }
        }

        Console.WriteLine(count);

        // Time Complexity: O(n)
        // Extra Space: O(1), excluding the small input-token buffer.
    }
}
