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

class Solution
{
    static void Main(string[] args)
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;

        int m, n;

        if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out m) ||
            !int.TryParse((index < tokens.Length ? tokens[index++] : ""), out n) || m < 0 || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] first = new int[m + n];
        int[] second = new int[n];

        for (int i = 0; i < m; i++)
        {
            if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out first[i]))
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
            if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out second[i]))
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
