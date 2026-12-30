// Q52 - Maximum Points You Can Obtain from Cards
// Input: n, n card scores, then k (number of cards to choose).
// Prints only the answer for online-judge compatibility.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int n = int.Parse(input[inputIndex++]);
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] cardScore = new int[n];
        for (int readIndex = 0; readIndex < cardScore.Length; readIndex++)
            cardScore[readIndex] = int.Parse(input[inputIndex++]);
        int k = int.Parse(input[inputIndex++]);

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
