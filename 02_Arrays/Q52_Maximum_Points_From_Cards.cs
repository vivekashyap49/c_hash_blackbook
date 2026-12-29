// Q52 - Maximum Points You Can Obtain from Cards
// Input: n, n card scores, then k (number of cards to choose).
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

class Program
{
    // Reads integers separated by spaces or new lines.
    static string[] inputTokens = new string[0];
    static int tokenIndex = 0;

    static int ReadInt()
    {
        while (tokenIndex >= inputTokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                throw new InvalidOperationException("Not enough input was provided.");

            inputTokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        int value = int.Parse(inputTokens[tokenIndex]);
        tokenIndex++;
        return value;
    }

    static int[] ReadArray(int size)
    {
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = ReadInt();
        return array;
    }

    static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(" ", array));
    }

    static void Main()
    {
        int n = ReadInt();
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] cardScore = ReadArray(n);
        int k = ReadInt();

        if (k < 0 || k > n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long totalScore = 0;
        for (int i = 0; i < n; i++)
            totalScore = totalScore + cardScore[i];

        // Choosing k cards from the ends means leaving a middle window of n-k cards.
        int windowLength = n - k;

        if (windowLength == 0)
        {
            Console.WriteLine(totalScore);
            return;
        }

        long currentWindowSum = 0;
        for (int i = 0; i < windowLength; i++)
            currentWindowSum = currentWindowSum + cardScore[i];

        long minimumWindowSum = currentWindowSum;

        // Find the minimum-sum window of length n-k.
        for (int i = windowLength; i < n; i++)
        {
            currentWindowSum = currentWindowSum + cardScore[i];
            currentWindowSum = currentWindowSum - cardScore[i - windowLength];

            if (currentWindowSum < minimumWindowSum)
                minimumWindowSum = currentWindowSum;
        }

        long maximumScore = totalScore - minimumWindowSum;

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(maximumScore);
    }
}
