// Q04 - Merge Two Sorted Arrays
// Input:
// m n
// m integers of the first sorted array
// n integers of the second sorted array
// Output: The merged sorted array.
//
// We fill the first array from the back so that its original values
// are not overwritten before they are used.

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
        int m, n;

        if (!int.TryParse(ReadToken(), out m) ||
            !int.TryParse(ReadToken(), out n) || m < 0 || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] first = new int[m + n];
        int[] second = new int[n];

        for (int i = 0; i < m; i++)
        {
            if (!int.TryParse(ReadToken(), out first[i]))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (i > 0 && first[i] < first[i - 1])
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(ReadToken(), out second[i]))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (i > 0 && second[i] < second[i - 1])
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int firstIndex = m - 1;
        int secondIndex = n - 1;
        int writeIndex = m + n - 1;

        while (secondIndex >= 0)
        {
            if (firstIndex >= 0 && first[firstIndex] > second[secondIndex])
                first[writeIndex--] = first[firstIndex--];
            else
                first[writeIndex--] = second[secondIndex--];
        }

        Console.WriteLine(string.Join(" ", first));

        // Time Complexity: O(m + n)
        // Extra Space: O(n) for the second array.
    }
}
