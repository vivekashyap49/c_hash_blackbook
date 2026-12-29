// Q13 - Longest Consecutive Sequence
// Input: n, followed by n integers.
// Output: Length of the longest sequence of consecutive values.
// The values do not need to be next to each other in the input array.

using System;
using System.Collections.Generic;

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
            Console.WriteLine("INVALID INPUT");
            return;
        }

        HashSet<long> numbers = new HashSet<long>();

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!int.TryParse(ReadToken(), out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            numbers.Add(value);
        }

        int longestLength = 0;

        foreach (long number in numbers)
        {
            // Start counting only when the previous number is absent.
            if (!numbers.Contains(number - 1))
            {
                long current = number;
                int currentLength = 1;

                while (numbers.Contains(current + 1))
                {
                    current++;
                    currentLength++;
                }

                if (currentLength > longestLength)
                    longestLength = currentLength;
            }
        }

        Console.WriteLine(longestLength);

        // Time Complexity: O(n) average
        // Extra Space: O(n) for the HashSet.
    }
}
