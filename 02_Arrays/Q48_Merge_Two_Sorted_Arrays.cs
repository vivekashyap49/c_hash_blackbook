// Q48 - Merge Two Sorted Arrays Without Extra Space
// Input: m, n, m actual values of the first sorted array, then n values of the second sorted array.
// Prints only the answer for online-judge compatibility.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int m = int.Parse(input[inputIndex++]);
        int n = int.Parse(input[inputIndex++]);

        if (m < 0 || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Create m + n positions. The first m positions hold real values;
        // the remaining n positions are available for the merged values.
        int[] first = new int[m + n];

        for (int i = 0; i < m; i++)
            first[i] = int.Parse(input[inputIndex++]);

        int[] second = new int[n];
        for (int readIndex = 0; readIndex < second.Length; readIndex++)
            second[readIndex] = int.Parse(input[inputIndex++]);

        int firstIndex = m - 1;
        int secondIndex = n - 1;
        int writeIndex = m + n - 1;

        // Fill the first array from right to left.
        while (secondIndex >= 0)
        {
            if (firstIndex >= 0 && first[firstIndex] > second[secondIndex])
            {
                first[writeIndex] = first[firstIndex];
                firstIndex--;
            }
            else
            {
                first[writeIndex] = second[secondIndex];
                secondIndex--;
            }

            writeIndex--;
        }

        // The final sorted array is stored in first.
        // Time: O(m + n). Extra space: O(n) for the second input array.
        Console.WriteLine(string.Join(" ", first));
    }
}
