// Q25 - Count Handshakes in a Meeting
// Input:
// T (number of test cases), followed by T values of N.
// Values may be separated by spaces or new lines.
// Output: Number of unique handshakes for each test case.
//
// Every pair of different people shakes hands exactly once.
// Formula: N * (N - 1) / 2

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
        int testCases;

        if (!int.TryParse(ReadToken(), out testCases) || testCases < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        for (int i = 0; i < testCases; i++)
        {
            long people;

            if (!long.TryParse(ReadToken(), out people) ||
                people <= 0 || people >= 1000000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            long handshakes = people * (people - 1) / 2;
            Console.WriteLine(handshakes);
        }

        // Time Complexity: O(T)
        // Extra Space: O(1), excluding the small input-token buffer.
    }
}
