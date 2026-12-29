// Q11 - Best Time to Buy and Sell Stock
// Input: n, followed by n daily stock prices.
// Output: Maximum profit from one buy followed by one later sell.
// If no profit is possible, output 0.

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

        long minimumPrice = long.MaxValue;
        long maximumProfit = 0;

        for (int i = 0; i < n; i++)
        {
            long price;
            if (!long.TryParse(ReadToken(), out price) || price < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (price < minimumPrice)
                minimumPrice = price;

            long profit = price - minimumPrice;

            if (profit > maximumProfit)
                maximumProfit = profit;
        }

        Console.WriteLine(maximumProfit);

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
